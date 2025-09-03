using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaArrecadacaoAlimentos
{
    internal class Produto
    {
        public int CodProd { get; set; }
        public string Nome { get; set; }
        public long Quantidade { get; set; }    
        public decimal Peso { get; set; }
        public string Unidade { get; set; }
        public DateTime DataArrecadacao { get; set; }
        public DateTime DataValidade { get; set; }
        public decimal PesoTotal => (decimal)Quantidade * Peso;
    }
}
