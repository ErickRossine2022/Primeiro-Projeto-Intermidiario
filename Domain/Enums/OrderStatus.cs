using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTypeNumbers.Domain.Enums
{
    // Enumeração que representa os possíveis status de um pedido
    internal enum OrderStatus : int
    {
        // O atributo Description define a chave que será usada
        // para obter a descrição/tradução do status via ResourceManager

        [Description("OrderStatus_Canceled")]
        Canceled = 0, //Cancelado

        [Description("OrderStatus_Pending")]
        Pending = 1, //Aguardando Confirmação

        [Description("OrderStatus_Preparing")]
        Preparing = 2, //Preparando Produto

        [Description("OrderStatus_Ready")]
        Ready = 3, //Pedido Pronto

        [Description("OrderStatus_Delivered")]
        Delivered = 4, //Entregue
    }
}
