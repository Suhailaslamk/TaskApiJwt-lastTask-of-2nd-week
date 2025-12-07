using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskApiJwt.DTOs;
using TaskApiJwt.Models;
using TaskApiJwt.Repositories;

namespace TaskApiJwt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repo;
        public TasksController(ITaskRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Create([FromBody] TaskCreateDto dto)
        {
            var t = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status
            };
            var created = _repo.Create(t);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,User")]
        public IActionResult GetById(int id)
        {
            var item = _repo.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Update(int id, [FromBody] TaskUpdateDto dto)
        {
            var item = _repo.GetById(id);
            if (item == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Title)) item.Title = dto.Title;
            if (!string.IsNullOrWhiteSpace(dto.Description)) item.Description = dto.Description;
            if (!string.IsNullOrWhiteSpace(dto.Status)) item.Status = dto.Status;

            var ok = _repo.Update(item);
            if (!ok) return StatusCode(500, "Could not update.");
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var ok = _repo.Delete(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}