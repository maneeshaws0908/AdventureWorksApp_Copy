using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorksApp.Models
{
    [Table("Person", Schema = "Person")]
    public class Person
    {
        [Key]
        public int BusinessEntityID { get; set; }
        
        [Required]
        [StringLength(8)]
        public string PersonType { get; set; } = string.Empty;
        
        [StringLength(8)]
        public string? Title { get; set; }
        
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string? MiddleName { get; set; }
        
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
    }
}
