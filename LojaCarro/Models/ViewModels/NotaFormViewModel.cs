namespace LojaCarro.Models.ViewModels
{
    public class NotaFormViewModel
    {
        public Nota Nota { get; set; }
        public List<Cliente> Cliente { get; set; }
        public List<Vendedor> Vendedor { get; set; }
        public List<Carro> Carro { get; set; }
    }
}
