using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagament.Data;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : Controller
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;

        public ProjectController(IProjectRepository projectRepository,IMapper mapper )
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }


        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Project>))]
        public IActionResult GetProjects()
        {
            var projects = _mapper.Map<List<ProjectDto>>(_projectRepository.GetProjects());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(projects);
        }

        [HttpGet("{Id}")]
        public IActionResult GetProject(int Id)
        {
            if (!_projectRepository.ProjectExists(Id))
                return NotFound();

            var project = _mapper.Map<List<ProjectDto>>(_projectRepository.GetProject(Id));
            return Ok(project);
        }

        [HttpPost]
        public IActionResult CreateProject([FromBody] ProjectDto ProjectCreate)
        {
            if (ProjectCreate == null)
                return BadRequest("Veri gönderilmedi.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var project = _mapper.Map<Project>(ProjectCreate);
          //  project.CreatedDateTime = DateTime.Now;
            project.Status = true;


            if (!_projectRepository.CreateProject(project))
                return StatusCode(500, "Proje oluşturulamadı.");

            return Ok("Proje başarıyla oluşturuldu.");
        }

        [HttpPut("{Id}")]
        public IActionResult UpdateProject(int Id, [FromBody] ProjectDto ProjectUpdate)
        {
            if (ProjectUpdate== null || Id != ProjectUpdate.Id)
                return BadRequest(ModelState);

            var existingProject = _projectRepository.GetProject(Id);
            if (existingProject == null)
                return NotFound();

            _mapper.Map(ProjectUpdate, existingProject);

            if (!_projectRepository.UpdateProject(existingProject))
            {
                ModelState.AddModelError("", "Bir şeyler yanlış gitti, proje güncellenemedi.");
                return StatusCode(500, ModelState);
            }

            return NoContent(); 
        }

        [HttpDelete("soft/{Id}")]
        public IActionResult SoftDeleteProject(int Id)
        {
            if (!_projectRepository.SoftDeleteProject(Id))
                return NotFound("Silinecek proje bulunamadı.");

            return Ok("Proje başarıyla pasif hale getirildi.");
        }






    }
}
