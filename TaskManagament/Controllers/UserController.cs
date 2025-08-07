using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManagament.Dto;
using TaskManagament.Interfaces;
using TaskManagament.Models;

namespace TaskManagament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController:Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserController(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<UserDto>))]
        public IActionResult GetUsers()
        {
            var users = _mapper.Map<List<UserDto>>(_userRepository.GetUsers());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(users);
        }

        [HttpGet("{Id}")]
        public IActionResult GetUser(int Id)
        {
            if (!_userRepository.UserExists(Id))
                return NotFound();

            var user = _mapper.Map<UserDto>(_userRepository.GetUser(Id));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] UserDto userCreate)
        {
            if (userCreate == null)
                return BadRequest("Gönderilen veri boş.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _mapper.Map<User>(userCreate);
         //   user.CreatedDateTime = DateTime.Now;
            user.Status = true;

            if (!_userRepository.CreateUser(user))
                return StatusCode(500, "Kullanıcı oluşturulamadı.");

            return Ok("Kullanıcı başarıyla oluşturuldu.");
        }

        [HttpPut("{Id}")]
        public IActionResult UpdateUser(int Id, [FromBody] UserDto userUpdate)
        {
            if (userUpdate == null || Id != userUpdate.Id)
                return BadRequest(ModelState);

            var existingUser = _userRepository.GetUser(Id);
            if (existingUser == null)
                return NotFound();

            _mapper.Map(userUpdate, existingUser);

            if (!_userRepository.UpdateUser(existingUser))
                return StatusCode(500, "Kullanıcı güncellenemedi.");

            return NoContent();
        }

        [HttpDelete("soft/{Id}")]
        public IActionResult SoftDeleteUser(int Id)
        {
            if (!_userRepository.SoftDeleteUser(Id))
                return NotFound("Silinecek kullanıcı bulunamadı.");

            return Ok("Kullanıcı başarıyla pasif hale getirildi.");
        }
    }
}

