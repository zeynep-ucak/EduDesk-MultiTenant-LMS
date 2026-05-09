using Microsoft.AspNetCore.Mvc;
namespace LearningService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private static readonly List<string> Courses = new()
    {
        "C# ile Mikroservis Mimarisi",
        "Docker ve Konteynerizasyon",
        "RabbitMQ ile Asenkron İletişim"
    };

    [HttpGet("list")]
    public IActionResult GetCourses()
    {
        return Ok(Courses);
    }

    [HttpPost("add")]
    public IActionResult AddCourse([FromBody] string courseName)
    {
        if (string.IsNullOrWhiteSpace(courseName))
        {
            return BadRequest("Ders adı boş olamaz!");
        }

        Courses.Add(courseName);
        return Ok(new { Message = "Ders başarıyla sisteme eklendi", CourseName = courseName });
    }
}