using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LojaCarro.Models
{
    public class Nota
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        [Display(Name = "Data da Emissão")]
        public DateTime DataEmissao { get; set; } = DateTime.Now;
        public DateTime Garantia { get; set; }
        [Display(Name = "Valor")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal ValorVenda { get; set; }
        [Display(Name = "Cliente")]
        public int IdComprador { get; set; }
        [ForeignKey("IdComprador")]
        public Cliente Cliente { get; set; }
        [Display(Name = "Vendedor")]
        public int IdVendedor { get; set; }
        [ForeignKey("IdVendedor")]
        public Vendedor Vendedor { get; set; }
        [Display(Name = "Carro")]
        public int IdCarro { get; set; }
        [ForeignKey("IdCarro")]
        public Carro Carro { get; set; }
    }
}
