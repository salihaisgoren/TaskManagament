using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionController : Controller
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;

        public PermissionController(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetPermissions()
        {
            var permissions = _permissionRepository.GetPermissions();
            var permissionDtos = _mapper.Map<List<PermissionDto>>(permissions);
            return Ok(permissionDtos);
        }

        [HttpGet("{Id}")]
        public IActionResult GetPermission(int Id)
        {
            var permission = _permissionRepository.GetPermission(Id);
            if (permission == null)
                return NotFound();

            var permissionDto = _mapper.Map<PermissionDto>(permission);
            return Ok(permissionDto);
        }

        [HttpPost]
        public IActionResult CreatePermission([FromBody] PermissionDto permissionDto)
        {
            if (permissionDto == null)
                return BadRequest("Gönderilen veri boş.");

            var permission = _mapper.Map<Permission>(permissionDto);


            if (!_permissionRepository.CreatePermission(permission))
                return StatusCode(500, "Permission oluşturulamadı.");

            return Ok("Permission başarıyla oluşturuldu.");
        }

        [HttpPut("{Id}")]
        public IActionResult UpdatePermission(int Id, [FromBody] PermissionDto permissionDto)
        {
            if (permissionDto == null || Id != permissionDto.Id)
                return BadRequest("Veri hatalı.");

            var existingPermission = _permissionRepository.GetPermission(Id);
            if (existingPermission == null)
                return NotFound("Permission bulunamadı.");

            _mapper.Map(permissionDto, existingPermission);

            if (!_permissionRepository.UpdatePermission(existingPermission))
                return StatusCode(500, "Permission güncellenemedi.");

            return NoContent();
        }

        [HttpDelete("soft/{Id}")]
        public IActionResult SoftDeletePermission(int Id)
        {
            if (!_permissionRepository.SoftDeletePermission(Id))
                return NotFound("Permission bulunamadı.");

            return Ok("Permission pasif hale getirildi.");
        }
    }
}