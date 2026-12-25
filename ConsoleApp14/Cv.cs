using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class CV
    {
        public Guid Id { get; set; }
        public Guid WorkerId { get; set; }
        public string? Specialty { get; set; }
        public string? School { get; set; }
        public double UniversityAdmissionScore { get; set; }
        public List<Skill> Skills { get; set; }
        public List<Company> Companies { get; set; }
        public List<Language> Languages { get; set; }
        public bool HasHonorsDiploma { get; set; }
        public string? GitHubLink { get; set; }
        public string? LinkedInLink { get; set; }
        public CV()
        {
            Id = Guid.NewGuid();
            Skills = new List<Skill>();
            Companies = new List<Company>();
            Languages = new List<Language>();
        }
    }
}
