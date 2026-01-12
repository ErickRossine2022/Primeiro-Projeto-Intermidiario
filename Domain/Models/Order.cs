using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectTypeNumbers.Domain.Enums;
using ProjectTypeNumbers.Domain.Extensions;
using ProjectTypeNumbers.Domain.Service;

namespace ProjectTypeNumbers.Domain.Models
{
     internal class Order
     {
          //Codigo de Barra do Produto
          public int Id { get; private set; }
          //Preço do Produto
          public decimal Price { get; private set; }
          //Quantidade
          public int Quantity { get; set; }
          //Nome do Produto
          public string Name { get; private set; }
          //Pegar Exatamente o Momento do Pedido Feito
          public DateTime Moment { get; private set; }
          //Pegar o Estado do Produto
          public OrderStatus Status { get; private set; }
          //Pegar o Tipo de Pagamento
          public PaymentType Payment { get; private set; }


          //Construtor do Produto
          internal Order(string name, int quantity, DateTime moment)
          {
               Name = name ?? throw new ArgumentNullException(nameof(name));
               Quantity = quantity;
               Moment = moment;
               Id = InfoProduct.GetProductID(name);
               Price = InfoProduct.GetProductPrice(name);
               Status = OrderStatus.Pending;
          }

          //Confirmar Pedido

          internal void OrderConfirm(PaymentType payment)
          {
               Status = OrderStatus.Preparing;
               Payment = payment;
          }
          
          //Preparar Pedido
          internal bool OrderPreparing()
          {
               bool v = true;
               Status = OrderStatus.Ready;
               LoadScren.LoadingSystem(100, 30, v);
               return v;
          }

          //Entregar Pedido
          internal void OrderDelivered()
          {
               Status = OrderStatus.Delivered;
          }

          //Imprimir o Produto
          public override string ToString()
          {
               return $"{E._("OrderName")}: {Name} | {E._("OrderCode")}: {Id} | {E._("OrderPrice")}: {Price.ToString("F2", CultureInfo.InvariantCulture)} | {E._("OrderQuantity")}: {Quantity} | {E._("OrderDateTime")}: {Moment} | {E._("NameOrderStatus")}: {Status.GetDescription()}";
          }

     }
}
