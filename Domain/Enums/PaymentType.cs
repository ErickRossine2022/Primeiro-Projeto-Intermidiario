using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTypeNumbers.Domain.Enums
{
     // Enumeração que representa os possíveis status de um Tipo de Pagamento
     internal enum PaymentType
     {
          [Description("Money")]
          Money = 0,
          [Description("CreditCard")]
          CreditCard = 1,
          [Description("DebitCard")]
          DebitCard = 2,
          [Description("Pix")]
          Pix
     }
}
