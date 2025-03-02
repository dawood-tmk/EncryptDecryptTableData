using EncryptDecryptTableData.Contracts;

namespace EncryptDecryptTableData.Services
{
    public interface IPersonService
    {
        Task<List<PersonDto>> GetAllAsync();
        Task<PersonDto> GetByIdAsync(int id);
        Task AddAsync(PersonDto personDto);
    }
}
