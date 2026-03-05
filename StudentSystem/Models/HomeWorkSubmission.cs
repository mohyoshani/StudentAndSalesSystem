using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace StudentSystem.Models
{
    internal class HomeWorkSubmission
    {
        public int HomeWorkSubmissionId { get; set; }
        public string Content { get; set; }

        public ContentType Type { get; set; }
        public DateTime SubmissionTime { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public Course Course { get; set; } = null!;
        public Student Student { get; set; } = null!;
    }
}
