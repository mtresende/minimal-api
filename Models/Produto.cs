using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace PersistenciaDeDados.Models{
    public class Produto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string nome { get; set; } = string.Empty;
        public string codigo { get; set; } = string.Empty;
        public double preco { get; set; }
        public string descricao { get; set; } = string.Empty;
        public int quantiade { get; set; }
        public int avaliacao { get; set; }
        public string categoria { get; set; } = string.Empty;
    }
}