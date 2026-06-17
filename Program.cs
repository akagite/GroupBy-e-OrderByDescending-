using GroupBy___e_OrderByDescending__.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupBy___e_OrderByDescending__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GerenciadorVendas gerenciador = new GerenciadorVendas();

            gerenciador.AdicionarVenda("Notebook", "Eletrônicos", 2500.00m, new DateTime(2024, 6, 1));
            gerenciador.AdicionarVenda("Smartphone", "Eletrônicos", 1500.00m, new DateTime(2024, 6, 2));
            gerenciador.AdicionarVenda("Camiseta", "Roupas", 50.00m, new DateTime(2024, 6, 3));
            gerenciador.AdicionarVenda("Calça Jeans", "Roupas", 120.00m, new DateTime(2024, 6, 4));
            gerenciador.AdicionarVenda("Fone de Ouvido", "Eletrônicos", 200.00m, new DateTime(2024, 6, 5));

            gerenciador.agruparPorCategoria();
            gerenciador.CategoriaMaiorVenda();
        }
    }
}
