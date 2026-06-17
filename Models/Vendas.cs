using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupBy___e_OrderByDescending__.Models
{
    internal class Vendas
    {

        public int Id { get; set; }                   
        public string Produto { get; set; }            
        public string Categoria { get; set; }          
        public decimal Preco { get; private set; }     
        public DateTime Data { get; set; }             

        public Vendas(int id, string produto, string categoria, decimal preco, DateTime data)
        {
            Id = id;
            Produto = produto;
            Categoria = categoria;
            Preco = preco;
            Data = data;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Produto: {Produto}, Categoria: {Categoria}, Preço: {Preco}, Data: {Data}";
        }
    }
}
