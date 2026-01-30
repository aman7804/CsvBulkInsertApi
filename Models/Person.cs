using System.ComponentModel.DataAnnotations;

namespace CsvBulkInsertApi.Models
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty!;
        [Required]
        public int Age { get; set; }
        [Required]
        [StringLength(50)]
        public string City { get; set; } = string.Empty!;
    }
}
