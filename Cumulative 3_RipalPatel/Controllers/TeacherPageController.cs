using Cumulative_3_RipalPatel.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace Cumulative_3_RipalPatel.Controllers
{
    public class TeacherPageController : Controller
    {
        private readonly SchoolDbContext _context;

        public TeacherPageController(SchoolDbContext context)
        {
            _context = context;
        }

        public IActionResult Edit(int id)
        {
            MySqlConnection conn = _context.AccessDatabase();
            conn.Open();

            Teacher teacher = null;

            try
            {
                string query = "SELECT * FROM teachers WHERE teacherid = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    teacher = new Teacher
                    {
                        TeacherId = Convert.ToInt32(reader["teacherid"]),
                        TeacherFname = reader["teacherfname"].ToString(),
                        TeacherLname = reader["teacherlname"].ToString(),
                        EmployeeNumber = reader["employeenumber"].ToString(),
                        HireDate = Convert.ToDateTime(reader["hiredate"]),
                        Salary = Convert.ToDecimal(reader["salary"])
                    };
                }
                reader.Close();
            }
            catch (Exception)
            {
                // Handle exceptions
            }
            finally
            {
                conn.Close();
            }

            if (teacher == null)
            {
                return NotFound();
            }

            return View(teacher);
        }
    }
}