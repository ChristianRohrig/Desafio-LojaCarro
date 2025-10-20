using System.ComponentModel.DataAnnotations;

namespace LojaCarro.Models
{
    public class Vendedor
    {
        public int Id { get; set; }
        [Required]
        [MinLength(2), MaxLength(40)]
        public string Nome { get; set; }
        public DateTime DataEmissao { get; set; } = DateTime.Now;
        [Required]
        public string Matricula { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public double Salario { get; set; }
    }
}
