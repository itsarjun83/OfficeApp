using System.ComponentModel.DataAnnotations;

namespace OfficeApp
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Department name is required")]
            [Display(Name = "Department Name")]
        [MinLength(2, ErrorMessage = "At least 2 character required")]
        [MaxLength(55, ErrorMessage = "Department name cannot be more then 55")]
        public string Name { get; set; }
    }
}