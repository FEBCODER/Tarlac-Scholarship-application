using Microsoft.Data.SqlClient;
using scholarship_Application.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace scholarship_Application.Data;

public static class AppRepository
{
    public static User? SignIn(string username, string password)
    {
        using SqlConnection connection = Db.Open();

        // Try username, or match the part before '@' in the stored email
        // This allows login with just the local-part (e.g. 'ana.reyes') when
        // the full email is 'ana.reyes@tarlac.gov.ph' (any domain after @)
        using SqlCommand command = new(
            "SELECT Id, Username, PasswordHash, Salt, FullName, StudentNumber, IsAdmin " +
            "FROM dbo.Users WHERE Username = @Username " +
            "   OR LEFT(Email, CHARINDEX('@', Email + '@') - 1) = @Username", connection);
        command.Parameters.AddWithValue("@Username", username.Trim());

        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        string storedHash = reader.GetString(2);   // PasswordHash
        string storedSalt = reader.GetString(3);   // Salt

        if (!PasswordHasher.Verify(password, storedSalt, storedHash))
        {
            return null;
        }

        bool isAdmin = reader.GetBoolean(6);
        return new User
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            FullName = reader.GetString(4),
            StudentNumber = reader.IsDBNull(5) ? "" : reader.GetString(5),
            IsAdmin = isAdmin,
            Role = isAdmin ? UserRole.Admin : UserRole.Staff,
            Password = storedHash
        };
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
                Gpa = reader.GetDecimal(5),
                AnnualIncome = reader.GetDecimal(6),
                Status = reader.GetString(7),
                SubmittedAt = reader.GetDateTime(8),
                Remarks = reader.IsDBNull(9) ? "" : reader.GetString(9),
                IsRecommended = reader.GetBoolean(10),
                RecommendedAward = reader.GetDecimal(11),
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
                (StudentNumber, FullName, Email, School, ScholarshipType, Gpa, AnnualIncome,
                 Status, SubmittedAt, Remarks, IsRecommended, RecommendedAward, RecommendationReason, Photo)
            VALUES
                (@student, @name, @email, @school, @type, @gpa, @income,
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
        command.Parameters.AddWithValue("@school", application.School);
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

    public static bool AddUser(string username, string password, string fullName,
                               string email, string studentNumber, bool isAdmin)
    {
        using SqlConnection connection = Db.Open();

        // Check if username already exists (username = local-part before @)
        using SqlCommand checkCmd = new(
            "SELECT COUNT(*) FROM dbo.Users WHERE Username = @u", connection);
        checkCmd.Parameters.AddWithValue("@u", username.Trim());
        if ((int)checkCmd.ExecuteScalar() > 0)
        {
            return false;
        }

        // Check if email local-part already exists (ignore @ domain)
        // e.g., 'ana.reyes' matches both 'ana.reyes@tarlac.gov.ph' and 'ana.reyes@school.edu.ph'
        using SqlCommand checkEmail = new(
            "SELECT COUNT(*) FROM dbo.Users WHERE LEFT(Email, CHARINDEX('@', Email + '@') - 1) = @localpart", connection);
        checkEmail.Parameters.AddWithValue("@localpart", username.Trim());
        if ((int)checkEmail.ExecuteScalar() > 0)
        {
            return false;
        }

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
}
