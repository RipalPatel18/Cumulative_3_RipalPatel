using Cumulative_3_RipalPatel.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace Cumulative_3_RipalPatel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherAPIController : ControllerBase
    {
        private readonly SchoolDbContext _context;

        public TeacherAPIController(SchoolDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Updates a teacher in the database using a PUT request.
        /// </summary>
        /// <param name="id">The ID of the teacher to update.</param>
        /// <param name="teacherInfo">The new teacher information from the request body.</param>
        /// <returns>An action result indicating the status of the update.</returns>
        [HttpPut("{id}")]
        public IActionResult UpdateTeacher(int id, [FromBody] Teacher teacherInfo)
        {
            // Server-side initiative marks validation
            if (string.IsNullOrEmpty(teacherInfo.TeacherFname) || string.IsNullOrEmpty(teacherInfo.TeacherLname))
            {
                return BadRequest("Teacher name cannot be empty.");
            }
            if (teacherInfo.HireDate > DateTime.Now)
            {
                return BadRequest("Hire date cannot be in the future.");
            }
            if (teacherInfo.Salary < 0)
            {
                return BadRequest("Salary cannot be less than zero.");
            }

            MySqlConnection conn = _context.AccessDatabase();
            conn.Open();

            try
            {
                // Check if the teacher exists (Initiative mark)
                string checkQuery = "SELECT COUNT(*) FROM teachers WHERE teacherid = @id";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@id", id);
                long count = (long)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    return NotFound("Teacher not found.");
                }

                // Prepare the UPDATE query
                string updateQuery = "UPDATE teachers SET teacherfname = @fname, teacherlname = @lname, employeenumber = @employeenum, hiredate = @hiredate, salary = @salary WHERE teacherid = @id";

                MySqlCommand cmd = new MySqlCommand(updateQuery, conn);

                cmd.Parameters.AddWithValue("@fname", teacherInfo.TeacherFname);
                cmd.Parameters.AddWithValue("@lname", teacherInfo.TeacherLname);
                cmd.Parameters.AddWithValue("@employeenum", teacherInfo.EmployeeNumber);
                cmd.Parameters.AddWithValue("@hiredate", teacherInfo.HireDate);
                cmd.Parameters.AddWithValue("@salary", teacherInfo.Salary);
                cmd.Parameters.AddWithValue("@id", id);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    return NoContent(); // Success, 204 No Content
                }
                else
                {
                    // This case should be rare if the check above passed, but it's a good fallback
                    return StatusCode(500, "An error occurred while updating the teacher.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }
    }
}