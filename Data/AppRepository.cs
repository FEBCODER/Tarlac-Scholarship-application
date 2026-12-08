using Microsoft.Data.SqlClient;
using scholarship_Application.Models;

namespace scholarship_Application.Data
{
    public static class AppRepository
    {
        public static User? SignIn(string username, string password)
        {
            using SqlConnection connection = Db.Open();

            using SqlCommand command = new(
                """
                SELECT Id, Username, PasswordHash, Salt, FullName,
                       ISNULL(StudentNumber, '') AS StudentNumber, IsAdmin
                FROM dbo.Users
                WHERE Username = @username
                """, connection);
            command.Parameters.AddWithValue("@username", username.Trim());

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

        public static List<ScholarshipApplication> List(string? studentNumber, string status)
        {
            List<ScholarshipApplication> rows = [];

            using SqlConnection connection = Db.Open();

            string where = "WHERE (@student = '' OR StudentNumber = @student)" +
                           " AND (@status = N'All' OR Status = @status)";
            using SqlCommand command = new($"SELECT * FROM dbo.Applications {where}", connection);
            command.Parameters.AddWithValue("@student", studentNumber ?? "");
            command.Parameters.AddWithValue("@status", status ?? "All");

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new ScholarshipApplication
                {
                    Id = reader.GetInt32(0),
                    StudentNumber = reader.GetString(1),
                    FullName = reader.GetString(2),
                    Email = reader.GetString(3),
                    ScholarshipType = reader.GetString(4),
                    Gpa = decimal.TryParse(reader.GetString(5), out var gpaVal) ? gpaVal : 0,
                    AnnualIncome = decimal.TryParse(reader.GetString(6), out var incomeVal) ? incomeVal : 0,
                    Status = reader.GetString(7),
                    SubmittedAt = reader.GetDateTime(8),
                    Remarks = reader.IsDBNull(9) ? "" : reader.GetString(9),
                    IsRecommended = reader.GetBoolean(10),
                    RecommendedAward = decimal.TryParse(reader.GetString(11), out var awardVal) ? awardVal : 0,
                    RecommendationReason = reader.GetString(12),
                    Photo = ImageStore.ToImage(reader.IsDBNull(13) ? null : (byte[])reader[13]),
                });
            }

            return rows.OrderByDescending(a => a.SubmittedAt).ToList();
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