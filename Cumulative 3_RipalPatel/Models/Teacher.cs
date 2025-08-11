using System.ComponentModel.DataAnnotations;

namespace Cumulative_3_RipalPatel.Models
{
    public class Teacher
    {
        /// <summary>
        /// The unique identifier for the teacher.
        /// </summary>
        public int TeacherId { get; set; }

        /// <summary>
        /// The first name of the teacher.
        /// </summary>
        public string TeacherFname { get; set; }

        /// <summary>
        /// The last name of the teacher.
        /// </summary>
        public string TeacherLname { get; set; }

        /// <summary>
        /// The teacher's employee number.
        /// </summary>
        public string EmployeeNumber { get; set; }

        /// <summary>
        /// The date the teacher was hired.
        /// </summary>
        public DateTime HireDate { get; set; }

        /// <summary>
        /// The teacher's salary.
        /// </summary>
        public decimal Salary { get; set; }
    }
}