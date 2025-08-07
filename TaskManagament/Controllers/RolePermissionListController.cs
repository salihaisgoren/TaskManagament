using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionListController:Controller
    {
        private readonly IRolePermissionListRepository _rolePermissionListRepository;
        private readonly IMapper _mapper;

        public RolePermissionListController(IRolePermissionListRepository rolePermissionListRepository, IMapper mapper)
        {
            _rolePermissionListRepository = rolePermissionListRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetRolePermissionLists()
        {
            var rolePermissionLists = _rolePermissionListRepository.GetRolePermissionLists();
            var rolePermissionListDtos = _mapper.Map<ICollection<RolePermissionListDto>>(rolePermissionLists);
            return Ok(rolePermissionListDtos);
        }

        [HttpGet("{Id}")]
        public IActionResult GetRolePermissionList(int Id)
        {
            if (!_rolePermissionListRepository.RolePermissionListExists(Id))
                return NotFound();

            var rolePermissionList = _rolePermissionListRepository.GetRolePermissionList(Id);
            var rolePermissionListDto = _mapper.Map<RolePermissionListDto>(rolePermissionList);
            return Ok(rolePermissionListDto);
        }

        [HttpPost]
        public IActionResult CreateRolePermissionList([FromBody] RolePermissionListDto rolePermissionListDto)
        {
            if (rolePermissionListDto == null)
                return BadRequest("Gönderilen veri boş.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var rolePermissionList = _mapper.Map<RolePermissionList>(rolePermissionListDto);
         //   rolePermissionList.CreatedDateTime = System.DateTime.Now;
            rolePermissionList.Status = true;

            if (!_rolePermissionListRepository.CreateRolePermissionList(rolePermissionList))
                return StatusCode(500, "Rol-İzin listesi oluşturulamadı.");

            return Ok("Rol-İzin listesi başarıyla oluşturuldu.");
        }

        [HttpPut("{Id}")]
        public IActionResult UpdateRolePermissionList(int Id, [FromBody] RolePermissionListDto rolePermissionListDto)
        {
            if (rolePermissionListDto == null || Id != rolePermissionListDto.Id)
                return BadRequest();

            var existing = _rolePermissionListRepository.GetRolePermissionList(Id);
            if (existing == null)
                return NotFound();

            _mapper.Map(rolePermissionListDto, existing);

            if (!_rolePermissionListRepository.UpdateRolePermissionList(existing))
                return StatusCode(500, "Rol-İzin listesi güncellenemedi.");

            return NoContent();
        }

        [HttpDelete("soft/{Id}")]
        public IActionResult SoftDeleteRolePermissionList(int Id)
        {
            if (!_rolePermissionListRepository.SoftDeleteRolePermissionList(Id))
                return NotFound("Silinecek Rol-İzin listesi bulunamadı.");

            return Ok("Rol-İzin listesi başarıyla pasif hale getirildi.");
        }
    }
}

