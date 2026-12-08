using System;
using System.Drawing;
using System.ComponentModel;

namespace scholarship_Application.Models
{
    public class ScholarshipApplication
    {
        public int Id { get; set; }

        public string StudentNumber { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string ScholarshipType { get; set; } = "";
        public string School { get; set; } = "";
        public decimal Gpa { get; set; }
        public decimal AnnualIncome { get; set; }
        public string Status { get; set; } = "Submitted";
        public DateTime SubmittedAt { get; set; }
        public string Remarks { get; set; } = "";
        public bool IsRecommended { get; set; }
        public decimal RecommendedAward { get; set; }
        public string RecommendationReason { get; set; } = "";

        [Browsable(false)]
        public Image? Photo { get; set; }

        [Browsable(false)]
        public string Display
        {
            get
            {
                return $"{Id} | {FullName} ({StudentNumber}) | {ScholarshipType} | {Status}";
            }
        }
    }
}
