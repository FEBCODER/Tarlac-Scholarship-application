using Microsoft.Data.SqlClient;
using scholarship_Application.Models;

namespace scholarship_Application.Data
{
    public static class AppRepository
    {
        public static User? SignIn(string loginInput, string password)
        {
            using SqlConnection connection = Db.Open();

            using SqlCommand command = new(
                """
                SELECT Id, Username, PasswordHash, Salt, FullName,
                       ISNULL(StudentNumber, '') AS StudentNumber, IsAdmin
                FROM dbo.Users
                WHERE Username = @login OR Email = @login
                """, connection);
            command.Parameters.AddWithValue("@login", loginInput.Trim());

            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read() || !PasswordHasher.Verify(password, reader.GetString(3), reader.GetString(2)))
            {
                return null;
            }

            return new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                FullName = reader.GetString(4),
                StudentNumber = reader.GetString(5),
                IsAdmin = reader.GetBoolean(6),
                Role = reader.GetBoolean(6) ? UserRole.Admin : UserRole.Staff
            };
        }

        public static bool AddUser(string username, string password, string fullName,
                                   string email, string studentNumber, bool isAdmin)
        {
            using SqlConnection connection = Db.Open();

            // Check if username already exists
            using SqlCommand checkCmd = new(
                "SELECT COUNT(*) FROM dbo.Users WHERE Username = @u", connection);
            checkCmd.Parameters.AddWithValue("@u", username.Trim());
            if ((int)checkCmd.ExecuteScalar() > 0)
            {
                return false;
            }

            // Simply save the user - accept any email (no duplicate check on email local-part)
            // The @ domain is stored as-is; only username is checked for existence
            (string salt, string hash) = PasswordHasher.Hash(password);

            using SqlCommand cmd = new(@"
                INSERT INTO dbo.Users (Username, PasswordHash, Salt, FullName, Email, StudentNumber, IsAdmin)
                VALUES (@u, @p, @s, @f, @e, @sn, @ia)", connection);
            cmd.Parameters.AddWithValue("@u", username.Trim());
            cmd.Parameters.AddWithValue("@p", hash);
            cmd.Parameters.AddWithValue("@s", salt);
            cmd.Parameters.AddWithValue("@f", fullName.Trim());
            cmd.Parameters.AddWithValue("@e", email.Trim());
            cmd.Parameters.AddWithValue("@sn",
                string.IsNullOrWhiteSpace(studentNumber) ? (object)DBNull.Value : studentNumber.Trim());
            cmd.Parameters.AddWithValue("@ia", isAdmin);

            cmd.ExecuteNonQuery();
            return true;
        }

        /// <summary>
        /// Resets a user's password by updating the PasswordHash and Salt in the database.
        /// The username is matched case-insensitively after trimming.
        /// </summary>
        /// <param name="username">The username to reset the password for</param>
        /// <param name="newPassword">The new password to set (minimum 6 characters recommended)</param>
        /// <returns>true if the password was successfully reset, false if user not found</returns>
        public static bool ResetPassword(string username, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newPassword))
            {
                return false;
            }

            using SqlConnection connection = Db.Open();

            (string salt, string hash) = PasswordHasher.Hash(newPassword);

            using SqlCommand command = new(@"
                UPDATE dbo.Users
                SET PasswordHash = @p, Salt = @s
                WHERE Username = @u", connection);

            command.Parameters.AddWithValue("@p", hash);
            command.Parameters.AddWithValue("@s", salt);
            command.Parameters.AddWithValue("@u", username.Trim());

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public static List<ScholarshipApplication> List(string? studentNumber, string status)
        {
            List<ScholarshipApplication> rows = [];

            using SqlConnection connection = Db.Open();

            string where = "WHERE (@student = '' OR StudentNumber = @student)" +
                           " AND (@status = N'All' OR Status = @status)";
            using SqlCommand command = new(
                $"""
                SELECT Id, StudentNumber, FullName, Email, ScholarshipType,
                       Gpa, AnnualIncome, Status, SubmittedAt, Remarks,
                       IsRecommended, RecommendedAward, RecommendationReason, Photo
                FROM dbo.Applications
                {where}
                ORDER BY SubmittedAt DESC
                """, connection);
            command.Parameters.AddWithValue("@student", studentNumber ?? "");
            command.Parameters.AddWithValue("@status", status ?? "All");

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new ScholarshipApplication
                {
                    Id = reader.GetInt32(0),
                    StudentNumber = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    FullName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    ScholarshipType = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Gpa = ReadDecimalSafe(reader, 5),
                    AnnualIncome = ReadDecimalSafe(reader, 6),
                    Status = reader.IsDBNull(7) ? "" : reader.GetString(7),
                    SubmittedAt = reader.GetDateTime(8),
                    Remarks = reader.IsDBNull(9) ? "" : reader.GetString(9),
                    IsRecommended = !reader.IsDBNull(10) && reader.GetBoolean(10),
                    RecommendedAward = ReadDecimalSafe(reader, 11),
                    RecommendationReason = reader.IsDBNull(12) ? "" : reader.GetString(12),
                    Photo = ImageStore.ToImage(reader.IsDBNull(13) ? null : (byte[])reader[13]),
                });
            }

            return rows;
        }

        private static decimal ReadDecimalSafe(SqlDataReader reader, int index)
        {
            if (reader.IsDBNull(index)) return 0m;
            object val = reader.GetValue(index);
            return decimal.TryParse(val.ToString(), out decimal result) ? result : 0m;
        }


        public static void Add(ScholarshipApplication application)
        {
            using SqlConnection connection = Db.Open();

            using SqlCommand command = new(
                """
                INSERT INTO dbo.Applications
                    (StudentNumber, FullName, Email, ScholarshipType, Gpa, AnnualIncome,
                     Status, SubmittedAt, Remarks, IsRecommended, RecommendedAward, RecommendationReason, Photo)
                VALUES
                    (@student, @name, @email, @type, @gpa, @income,
                     @status, @submitted, @remarks, @recommended, @award, @reason, @photo)
                """, connection);
            Fill(command, application);
            command.ExecuteNonQuery();
        }

        public static void SetStatus(int id, string status, string remarks)
        {
            using SqlConnection connection = Db.Open();

            using SqlCommand command = new(
                """
                UPDATE dbo.Applications
                SET Status = @status, Remarks = @remarks
                WHERE Id = @id
                """, connection);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@remarks", (object?)remarks ?? DBNull.Value);
            command.ExecuteNonQuery();
        }

        private static void Fill(SqlCommand command, ScholarshipApplication application)
        {
            command.Parameters.AddWithValue("@student", application.StudentNumber);
            command.Parameters.AddWithValue("@name", application.FullName);
            command.Parameters.AddWithValue("@email", application.Email);
            command.Parameters.AddWithValue("@type", application.ScholarshipType);
            command.Parameters.AddWithValue("@gpa", application.Gpa);
            command.Parameters.AddWithValue("@income", application.AnnualIncome);
            command.Parameters.AddWithValue("@status", application.Status);
            command.Parameters.AddWithValue("@submitted", application.SubmittedAt);
            command.Parameters.AddWithValue("@remarks",
                string.IsNullOrWhiteSpace(application.Remarks) ? DBNull.Value : application.Remarks);
            command.Parameters.AddWithValue("@recommended", application.IsRecommended);
            command.Parameters.AddWithValue("@award", application.RecommendedAward);
            command.Parameters.AddWithValue("@reason", application.RecommendationReason);
            command.Parameters.AddWithValue("@photo",
                (object?)ImageStore.ToBytes(application.Photo) ?? DBNull.Value);
        }
    }
}