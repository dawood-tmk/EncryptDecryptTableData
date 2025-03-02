using EncryptDecryptTableData.Contracts;

namespace EncryptDecryptTableData.Interfaces
{
    public interface IPersonRepository
    {

        Task<List<PersonDto>> GetAllAsync();
        Task<PersonDto> GetByIdAsync(int id);
        Task AddAsync(PersonDto personDto);

    }
}
