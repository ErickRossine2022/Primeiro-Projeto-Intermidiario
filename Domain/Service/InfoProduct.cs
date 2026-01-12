using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTypeNumbers.Domain.Service
{
    internal class InfoProduct
    {
        // Dicionário que armazena informações dos produtos.
        // A chave é o nome do produto e o valor é uma tupla contendo:
        // ID do produto (int) e preço (decimal).

        internal static readonly Dictionary<string, (int Id, decimal Price)> ProductInfo = new Dictionary<string, (int, decimal)>
        {
            {"Hambúrguer", (8948002, 25.00m)},
            {"X-tudo", (897098, 32.00m)},
            {"Misto Quente", (777889, 12.00m)},
            {"Arroz e Feijão", (5321990, 15.00m)},
            {"Salada", (1677002, 8.00m)},
            {"Coxinha", (2349900, 8.50m)},
            {"Pastel", (1233879, 5.50m)},
            {"Caldo de Cana", (1233879, 2.50m)},
            {"Refrigerante", (2015007, 12.50m)},
            {"Água", (1233879, 2.00m)},
        };

        // Retorna o preço do produto com base no nome informado.
        // Lança uma exceção caso o produto não seja encontrado.
        internal static decimal GetProductPrice(string name)
        {
            if (ProductInfo.TryGetValue(name, out var priceP))
                return priceP.Price;

            throw new ArgumentException($"Produto com nome '{name}' não encontrado.");
        }

        // Metodo que pega o ID do Produto
        // Retorna o ID do produto com base no nome informado.
        // Lança uma exceção caso o produto não seja encontrado.
        internal static int GetProductID(string name)
        {
            if (ProductInfo.TryGetValue(name, out var product))
                return product.Id;

            throw new ArgumentException($"Produto com nome '{name}' não encontrado.");
        }
    }
}
