using EncryptDecryptTableData.Contracts;
using EncryptDecryptTableData.Interfaces;

namespace EncryptDecryptTableData.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _personRepository;
        public PersonService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }
        public async Task AddAsync(PersonDto personDto)
        {
            await _personRepository.AddAsync(personDto);
        }

        public async Task<List<PersonDto>> GetAllAsync()
        {
            return await _personRepository.GetAllAsync();
        }

        public async Task<PersonDto> GetByIdAsync(int id)
        {
            return await _personRepository.GetByIdAsync(id);
        }
    }
}
