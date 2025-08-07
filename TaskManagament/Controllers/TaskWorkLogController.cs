using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskWorkLogController:Controller
    {
        private readonly ITaskWorkLogRepository _taskWorkLogRepository;
        private readonly IMapper _mapper;

        public TaskWorkLogController(ITaskWorkLogRepository taskWorkLogRepository, IMapper mapper)
        {
            _taskWorkLogRepository = taskWorkLogRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TaskWorkLogDto>))]
        public IActionResult GetTaskWorkLogs()
        {
            var logs = _mapper.Map<List<TaskWorkLogDto>>(_taskWorkLogRepository.GetTaskWorkLogs());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(logs);
        }

        [HttpGet("{Id}")]
        [ProducesResponseType(200, Type = typeof(TaskWorkLogDto))]
        [ProducesResponseType(404)]
        public IActionResult GetTaskWorkLog(int Id)
        {
            if (!_taskWorkLogRepository.TaskWorkLogExists(Id))
                return NotFound();

            var log = _mapper.Map<TaskWorkLogDto>(_taskWorkLogRepository.GetTaskWorkLog(Id));
            return Ok(log);
        }

        [HttpPost]
        public IActionResult CreateTaskWorkLog([FromBody] TaskWorkLogDto taskWorkLogCreate)
        {
            if (taskWorkLogCreate == null)
                return BadRequest("Veri gönderilmedi.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var log = _mapper.Map<TaskWorkLog>(taskWorkLogCreate);
          //  log.CreatedDateTime = DateTime.Now;
            log.Status = true;

            if (!_taskWorkLogRepository.CreateTaskWorkLog(log))
                return StatusCode(500, "Kayıt oluşturulamadı.");

            return Ok("Kayıt başarıyla oluşturuldu.");
        }

        [HttpPut("{Id}")]
        public IActionResult UpdateTaskWorkLog(int Id, [FromBody] TaskWorkLogDto taskWorkLogUpdate)
        {
            if (taskWorkLogUpdate == null || Id != taskWorkLogUpdate.Id)
                return BadRequest(ModelState);

            var existing = _taskWorkLogRepository.GetTaskWorkLog(Id);
            if (existing == null)
                return NotFound();

            _mapper.Map(taskWorkLogUpdate, existing);

            if (!_taskWorkLogRepository.UpdateTaskWorkLog(existing))
                return StatusCode(500, "Kayıt güncellenemedi.");

            return NoContent();
        }

        [HttpDelete("soft/{Id}")]
        public IActionResult SoftDeleteTaskWorkLog(int Id)
        {
            if (!_taskWorkLogRepository.SoftDeleteTaskWorkLog(Id))
                return NotFound("Silinecek kayıt bulunamadı.");

            return Ok("Kayıt başarıyla pasif hale getirildi.");
        }

        /*      [HttpGet("ByTask/{TaskId}")]
              public IActionResult GetTaskWorkLogsByTaskId(int TaskId)
              {
                  var logs = _taskWorkLogRepository.GetTaskWorkLogsByTaskId(TaskId);

                  if (logs == null || !logs.Any())
                      return NotFound("Bu Task için çalışma kaydı bulunamadı.");

                  var logsDto = _mapper.Map<List<TaskWorkLogDto>>(logs);
                  return Ok(logsDto);
              }
        */

        [HttpGet("ByTaskId/{TaskId}")]
        public IActionResult GetTaskWorkLogsByTaskIdWithJoin(int TaskId)
        {
            var result = _taskWorkLogRepository.GetTaskWorkLogsByTaskIdWithJoin(TaskId);

            if (result == null || !result.Any())
            {
                return NotFound("Bu ID'ye sahip worklog bulunamadı.");
            }

            return Ok(result);
        }






    }
}

