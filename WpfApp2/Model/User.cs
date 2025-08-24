using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetPlannerApp.Model
{
    public class User
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        [MaxLength(24)]
        [Required]
        public string UserName { get; set; }


        [MinLength(4, ErrorMessage = "Минимальная длина пароля - 4 символа.")]
        [MaxLength(12, ErrorMessage = "Максимальная длина пароля - 12 символов.")]
        [Required]
        public string Password { get; set; }
    }
}