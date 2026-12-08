using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    internal class Homework
    {
        public int HomeworkId { get; set; }

        public string Content { get; set; }

        public HomeworkContentType ContentType { get; set; }

        public DateTime SubmissionTime { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }
    }
    public enum HomeworkContentType
    {
        Application,
        Pdf,
        Zip
    }
}
