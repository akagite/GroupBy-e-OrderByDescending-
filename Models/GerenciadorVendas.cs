using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GroupBy___e_OrderByDescending__.Models
{
    internal class GerenciadorVendas
    {
        int novoId = 0;
        private List<Vendas> vendas = new List<Vendas>();

        public void AdicionarVenda(string produto, string categoria, decimal preco, DateTime data)
        {
            if (preco <= 0)
            {
                throw new ArgumentException("O preço deve ser um valor positivo.");
            }

            if (vendas.Count == 0)
            {
                novoId = 1;
            }
            else
            {
                novoId = vendas.Count + 1;
            }

            Vendas novaVenda = new Vendas(novoId, produto, categoria, preco, data);

            vendas.Add(novaVenda);
        }

        public void agruparPorCategoria()
        {
            Console.WriteLine("===Vendas agrupadas por categoria====");
            var categorias = vendas.GroupBy(v => v.Categoria);

            foreach (var categoria in categorias)
            {
                Console.WriteLine($"Categoria: {categoria.Key}");

                var vendasOdenadas = categoria.OrderByDescending(v => v.Preco).ToList();

                foreach (var venda in vendasOdenadas)
                {
                    Console.WriteLine($"  - {venda.Produto}: {venda.Preco:C}");
                }
            }
        }

        public void CategoriaMaiorVenda() 
        { 
            Console.WriteLine("===Categoria com maior venda====");
            var categoriaMaiorVenda = vendas.OrderByDescending(v => v.Preco).First();

            Console.WriteLine($"Categoria: {categoriaMaiorVenda.Categoria}");
            Console.WriteLine($"Produto: {categoriaMaiorVenda.Produto}");
            Console.WriteLine($"Preço: {categoriaMaiorVenda.Preco:C}");

        }
    }
}
