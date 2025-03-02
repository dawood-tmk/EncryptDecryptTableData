using System.ComponentModel.DataAnnotations;

namespace EncryptDecryptTableData.Models
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }  // Will store encrypted data
        [Required]
        public string Email { get; set; } // Will store encrypted data
    }
}
