using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Rn = 1, Name = "Rahul", Batch = "B1", Marks = 85 },
            new Student { Rn = 2, Name = "Priya", Batch = "B2", Marks = 90 }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(students);

        [HttpGet("{rn}")]
        public IActionResult GetById(int rn)
        {
            var student = students.FirstOrDefault(s => s.Rn == rn);
            return student == null ? NotFound() : Ok(student);
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            students.Add(student);
            return Ok(student);
        }

        [HttpPut("{rn}")]
        public IActionResult Update(int rn, Student updated)
        {
            var student = students.FirstOrDefault(s => s.Rn == rn);
            if (student == null) return NotFound();

            student.Name = updated.Name;
            student.Batch = updated.Batch;
            student.Marks = updated.Marks;
            return Ok(student);
        }

        [HttpDelete("{rn}")]
        public IActionResult Delete(int rn)
        {
            var student = students.FirstOrDefault(s => s.Rn == rn);
            if (student == null) return NotFound();

            students.Remove(student);
            return Ok();
        }
    }
}
