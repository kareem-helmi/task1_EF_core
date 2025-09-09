using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_core_task1.models
{
    public class Project
    {
        [Key] // Primary Key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Identity column
        public int Id { get; set; }

        [Column(TypeName = "varchar(50)")] // varchar(50)
        [Required] // not null
        public string Name { get; set; } = "Ourproject"; // default value

        [Column(TypeName = "money")] // Money datatype
        [Range(500000, 3500000)] // Range constraint
        public decimal Cost { get; set; }
    }
}
