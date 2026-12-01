using System.ComponentModel.DataAnnotations;

namespace teste.Models
{
    public class Servico
    {
        public int Id {get; set;}

        [Required(ErrorMessage = "o nome é obrigatório")]
        public string Nome {get; set;}

        [Required(ErrorMessage = "a descrição é obrigatória")]
        public string Descricao {get; set;}

        [Range(0.01, double.MaxValue, ErrorMessage = "o preço deve ser superior a 0")]
        public double Preco {get; set;}
    }
}