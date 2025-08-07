using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController:Controller
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public RoleController(IRoleRepository roleRepository,IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<RoleDto>))]
        public IActionResult GetRoles()
        {
            var roles = _mapper.Map<List<RoleDto>>(_roleRepository.GetRoles());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(roles);
        }

        [HttpGet("{Id}")]
        public IActionResult GetRole(int Id)
        {
            if (!_roleRepository.RoleExists(Id))
                return NotFound();

            var role = _mapper.Map<RoleDto>(_roleRepository.GetRole(Id));
            return Ok(role);
        }

        [HttpPost]
        public IActionResult CreateRole([FromBody] RoleDto roleCreate)
        {
            if (roleCreate == null)
                return BadRequest("Veri gönderilmedi.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var role = _mapper.Map<Role>(roleCreate);
         //   role.CreatedDateTime = DateTime.Now;
            role.Status = true;

            if (!_roleRepository.CreateRole(role))
                return StatusCode(500, "Rol oluşturulamadı.");

            return Ok("Rol başarıyla oluşturuldu.");
        }

        [HttpPut("{Id}")]
        public IActionResult UpdateRole(int Id, [FromBody] RoleDto roleUpdate)
        {
            if (roleUpdate == null || Id != roleUpdate.Id)
                return BadRequest(ModelState);

            var existingRole = _roleRepository.GetRole(Id);
            if (existingRole == null)
                return NotFound();

            _mapper.Map(roleUpdate, existingRole);

            if (!_roleRepository.UpdateRole(existingRole))
                return StatusCode(500, "Rol güncellenemedi.");

            return NoContent();
        }

        [HttpDelete("soft/{Id}")]
        public IActionResult SoftDeleteRole(int Id)
        {
            if (!_roleRepository.SoftDeleteRole(Id))
                return NotFound("Silinecek rol bulunamadı.");

            return Ok("Rol başarıyla pasif hale getirildi.");
        }
    }
}
    

