using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    internal class Resource
    {
        public int ResourceId { get; set; } 
        public string Name { get; set; }
        public string URL { get; set; }
        public ResourceType Type { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; } = null!;

    }
}
