using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BudgetPlannerApp.Model;

namespace BudgetPlannerApp.Model
{
    class Incomes
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        [MaxLength(250)]
        public string Description { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime IncomeDate { get; set; }

        [Required]
        public int IncomesListId { get; set; }

        [Required]
        public int UserId { get; set; }
    }
}
