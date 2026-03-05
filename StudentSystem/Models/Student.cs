using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public DateTime? BirthDay { get; set; }
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
