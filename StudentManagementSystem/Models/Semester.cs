using System;

namespace StudentManagementSystem.Models
{
    internal class Semester
    {
        public string SemesterId { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationOpenDate { get; set; }
        public DateTime RegistrationCloseDate { get; set; }

        public Semester()
        {
        }

        public Semester(string semesterId, string name, DateTime startDate, DateTime endDate,
                         DateTime registrationOpenDate, DateTime registrationCloseDate)
        {
            SemesterId = semesterId;
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
            RegistrationOpenDate = registrationOpenDate;
            RegistrationCloseDate = registrationCloseDate;
        }
    }
}
