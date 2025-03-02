using EncryptDecryptTableData.Contracts;
using EncryptDecryptTableData.Data;
using EncryptDecryptTableData.Interfaces;
using EncryptDecryptTableData.Models;
using Microsoft.EntityFrameworkCore;

namespace EncryptDecryptTableData.Repositories
{

    public class PersonRepository : IPersonRepository
    {
        private readonly ApplicationDbContext _context;
        public PersonRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(PersonDto personDto)
        {
            var person = new Person
            {
                Name = EncryptionHelper.Encrypt(personDto.Name),
                Email = EncryptionHelper.Encrypt(personDto.Email)
            };
            _context.persons.Add(person);
            await _context.SaveChangesAsync();
        }

        public async Task<List<PersonDto>> GetAllAsync()
        {
            var persons = await _context.persons.ToListAsync();

            return persons.Select(p => new PersonDto
            {
                Id = p.Id,
                Name = EncryptionHelper.Decrypt(p.Name),
                Email = EncryptionHelper.Decrypt(p.Email)
            }).ToList();

        }

        public async Task<PersonDto> GetByIdAsync(int id)
        {
            var PersonData = await _context.persons.FindAsync(id);
            if (PersonData == null) return null;

            return new PersonDto
            {
                Id = PersonData.Id,
                Name = EncryptionHelper.Decrypt(PersonData.Name),
                Email = EncryptionHelper.Decrypt(PersonData.Email)
            };




        }
    }
}
