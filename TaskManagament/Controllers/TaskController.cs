using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManagament.Dto;
using TaskManagament.Interfaces;

namespace TaskManagament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController:Controller
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public TaskController(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TaskDto>))]
        public IActionResult GetTasks()
        {
            var tasks = _mapper.Map<List<TaskDto>>(_taskRepository.GetTasks());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(tasks);
        }

        [HttpGet("{Id}")]
        public IActionResult GetTask(int Id)
        {
            if (!_taskRepository.TaskExists(Id))
                return NotFound();

            var task = _mapper.Map<TaskDto>(_taskRepository.GetTask(Id));
            return Ok(task);
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskDto taskCreate)
        {
            if (taskCreate == null)
                return BadRequest("Veri gönderilmedi.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var task = _mapper.Map<TaskManagament.Models.Task>(taskCreate);
            
            if (!_taskRepository.CreateTask(task))
                return StatusCode(500, "Görev oluşturulamadı.");

            return Ok("Görev başarıyla oluşturuldu.");
        }

        [HttpPut("{Id}")]
        public IActionResult UpdateTask(int Id, [FromBody] TaskDto taskUpdate)
        {
            if (taskUpdate == null || Id != taskUpdate.Id)
                return BadRequest(ModelState);

            var existingTask = _taskRepository.GetTask(Id);
            if (existingTask == null)
                return NotFound();

            _mapper.Map(taskUpdate, existingTask);

            if (!_taskRepository.UpdateTask(existingTask))
                return StatusCode(500, "Görev güncellenemedi.");

            return NoContent();
        }

        [HttpDelete("soft/{Id}")]
        public IActionResult SoftDeleteTask(int Id)
        {
            if (!_taskRepository.SoftDeleteTask(Id))
                return NotFound("Silinecek görev bulunamadı.");

            return Ok("Görev başarıyla pasif hale getirildi.");
        }
    }
}

