using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using VisualAPPAPI.Data;
using VisualAPPAPI.DTOs;
using VisualAPPAPI.Model;

namespace VisualAPPAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public StudentsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet("GetAllStudents")]
        public async Task<ActionResult<IEnumerable<StudentMaster>>> GetStudents()
        {
            var result = await _context.student_master
         .Include(s => s.Subjects)
         .Select(s => new StudentListDto
         {
             StuId = s.StuId,
             Name = s.Name,
             Age = s.Age,
             Address = s.Address,
             StateId = s.StateId,
             PhoneNumber = s.PhoneNumber,
             PhotoPath = s.PhotoPath,
             Subjects = string.Join(", ", s.Subjects.Select(sub => sub.SubjectName))
         })
         .ToListAsync();

            return Ok(result);
        }
        

        [HttpGet("GetStudentById/{id}")]
        public async Task<ActionResult<StudentMaster>> GetStudent(int id)
        {
            var student = await _context.student_master
                .Include(s => s.Subjects)
                .FirstOrDefaultAsync(x => x.StuId == id);

            if (student == null)
                return NotFound();

            return student;
        }

        [HttpPost("CreateStudent")]
        public async Task<ActionResult> CreateStudent([FromForm] StudentCreateUpdateDto dto)
        {
            var student = new StudentMaster
            {
                Name = dto.Name,
                Age = dto.Age,
                Address = dto.Address,
                StateId = dto.StateId,
                PhoneNumber = dto.PhoneNumber
            };

            if (dto.Photo != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Photo.FileName);
                var savePath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

                var filePath = Path.Combine(savePath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.Photo.CopyToAsync(stream);
                student.PhotoPath = "uploads/" + fileName;
            }

            _context.student_master.Add(student);
            await _context.SaveChangesAsync();

            if (dto.Subjects != null)
            {
                foreach (var sub in dto.Subjects)
                {
                    _context.student_detail.Add(new StudentDetail
                    {
                        StuId = student.StuId,
                        SubjectName = sub
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Student created successfully" });
        }

        [HttpPut("UpdateStudent/{id}")]
        public async Task<ActionResult> UpdateStudent(int id, [FromForm] StudentCreateUpdateDto dto)
        {
            var student = await _context.student_master.Include(s => s.Subjects)
                .FirstOrDefaultAsync(s => s.StuId == id);

            if (student == null)
                return NotFound();

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Address = dto.Address;
            student.StateId = dto.StateId;
            student.PhoneNumber = dto.PhoneNumber;

            if (dto.Photo != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Photo.FileName);
                var savePath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
                if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
                var filePath = Path.Combine(savePath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.Photo.CopyToAsync(stream);
                student.PhotoPath = "uploads/" + fileName;
            }

            _context.student_detail.RemoveRange(student.Subjects);
            await _context.SaveChangesAsync();

            if (dto.Subjects != null)
            {
                foreach (var sub in dto.Subjects)
                {
                    _context.student_detail.Add(new StudentDetail
                    {
                        StuId = student.StuId,
                        SubjectName = sub
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Student updated successfully" });
        }

        [HttpDelete("DeleteStudent/{id}")]
        public async Task<ActionResult> DeleteStudent(int id)
        {
            var student = await _context.student_master
                .Include(s => s.Subjects)
                .FirstOrDefaultAsync(s => s.StuId == id);

            if (student == null)
                return NotFound();

            _context.student_detail.RemoveRange(student.Subjects);
            _context.student_master.Remove(student);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Student deleted successfully" });
        }
    }
}
