using System.ComponentModel.DataAnnotations;

namespace LojaCarro.Models
{
    public class Carro
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        [MaxLength(4),MinLength(4)]
        public string AnoFabricacao { get; set; }
        [MinLength(4),MaxLength(4)]
        public string AnoModelo { get; set; }
        public string Chassi { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public double Preco {  get; set; }

    }
}
