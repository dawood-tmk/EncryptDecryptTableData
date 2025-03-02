using EncryptDecryptTableData.Contracts;
using EncryptDecryptTableData.Services;
using Microsoft.AspNetCore.Mvc;

namespace EncryptDecryptTableData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<PersonDto>>> GetAll()
        {
            return Ok(await _personService.GetAllAsync());
        }

        [HttpGet("GetByID")]
        public async Task<ActionResult<PersonDto>> GetById(int Id)
        {
            return Ok(await _personService.GetByIdAsync(Id));
        }

        [HttpPost]
        public async Task<ActionResult<PersonDto>> Add([FromBody] PersonDto personDto)
        {
            await _personService.AddAsync(personDto);
            return CreatedAtAction(nameof(GetById), new { Id = personDto.Id }, personDto);
        }


    }
}
