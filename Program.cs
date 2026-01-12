using System.Globalization;
using System.Xml.Linq;
using ProjectTypeNumbers.Domain.Enums;
using ProjectTypeNumbers.Domain.Models;
using ProjectTypeNumbers.Domain.Service;

namespace ProjectTypeNumbers
{
     public class Program
     {
          static void Main()
          {
               string? Name;
               bool sucess = true;
               int QuantityProduct = 0;

               DateTime MomentProduct = DateTime.Now;

               do
               {
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine(E._("Menu_Title"));
                    Console.WriteLine("------------------------------------------------");

                    // Mostrar Produtos Disponiveis
                    foreach (var cardapio in InfoProduct.ProductInfo)
                    {
                         Console.WriteLine(
                             $"{E._("OrderCode")}: {InfoProduct.GetProductID(cardapio.Key)}\t" +
                             $"{cardapio.Key}\t\t" +
                             $"{InfoProduct.GetProductPrice(cardapio.Key).ToString("F2", CultureInfo.InvariantCulture)}"
                         );
                    }

                    Console.WriteLine("------------------------------------------------");

                    Console.WriteLine($"\n{E._("Menu_BuyQuestion")}");
                    Console.WriteLine("------------------------------------------------");
                    Console.Write($"{E._("Prompt_ProductName")}: ");
                    Name = Console.ReadLine();

                    sucess = string.IsNullOrWhiteSpace(Name);

                    if (sucess)
                    {
                         Console.Clear();
                         Console.WriteLine("------------------------------------------------");
                         Console.WriteLine(E._("Info_EmptyName"));
                         Console.WriteLine(E._("Action_TryAgain"));
                         Console.WriteLine(E._("App_PressEnterToContinue"));
                         Console.WriteLine("------------------------------------------------");
                         Console.ReadLine();
                         Console.Clear();
                    }
               }
               while (sucess);

               Console.WriteLine("------------------------------------------------");
               Console.WriteLine(E._("App_PressEnterToContinue"));
               Console.WriteLine("------------------------------------------------");
               Console.ReadLine();
               Console.Clear();

               do
               {
                    Console.Write($"{E._("Prompt_Quantity")}: ");
                    string qt = Console.ReadLine() ?? "Nada Digitado";

                    sucess = !int.TryParse(qt, out QuantityProduct);

                    if (sucess)
                    {
                         Console.Clear();
                         Console.WriteLine("------------------------------------------------");
                         Console.WriteLine(E._("Error_InvalidQuantity"));
                         Console.WriteLine(E._("Action_TryAgain"));
                         Console.WriteLine(E._("App_PressEnterToContinue"));
                         Console.WriteLine("------------------------------------------------");
                         Console.ReadLine();
                         Console.Clear();
                    }

               }
               while (sucess);

               if (!InfoProduct.ProductInfo.ContainsKey(Name!))
               {
                    Console.Clear();
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine(E._("Error_ProductNotFound"));
                    Console.WriteLine(E._("App_PressEnterToContinue"));
                    Console.WriteLine("------------------------------------------------");
                    Console.ReadLine();
                    return;
               }

               var Product = new Order(Name!, QuantityProduct, MomentProduct);
               Console.WriteLine("------------------------------------------------------------------------------------");
               Console.WriteLine(Product);
               Console.WriteLine("------------------------------------------------------------------------------------");

               Console.WriteLine("------------------------------------------------");
               Console.WriteLine(E._("App_PressEnterToContinue"));
               Console.WriteLine("------------------------------------------------");
               Console.ReadLine();
               Console.Clear();

               do
               {
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine(E._("Payment_MenuTitle"));
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine($"1. {E._("Payment_Money")}");
                    Console.WriteLine($"2. {E._("Payment_CreditCard")}");
                    Console.WriteLine($"3. {E._("Payment_DebitCard")}");
                    Console.WriteLine($"4. {E._("Payment_Pix")}");
                    Console.WriteLine($"5. {E._("Action_Cancel")}");
                    Console.WriteLine("------------------------------------------------");

                    Console.Write($"{E._("Prompt_SelectOption")}: ");
                    string qt = Console.ReadLine() ?? "Nada Digitado";

                    sucess = !int.TryParse(qt, out int Option);

                    if (sucess)
                    {
                         Console.WriteLine("------------------------------------------------");
                         Console.WriteLine(E._("Error_InvalidNumber"));
                         Console.WriteLine(E._("App_PressEnterToContinue"));
                         Console.WriteLine("------------------------------------------------");
                         Console.ReadLine();
                         Console.Clear();
                    }
                    else
                    {
                         switch (Option)
                         {
                              case 1:
                                   Product.OrderConfirm(PaymentType.Money);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   Console.WriteLine(Product);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   break;
                              case 2:
                                   Product.OrderConfirm(PaymentType.CreditCard);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   Console.WriteLine(Product);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   break;
                              case 3:
                                   Product.OrderConfirm(PaymentType.DebitCard);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   Console.WriteLine(Product);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   break;
                              case 4:
                                   Product.OrderConfirm(PaymentType.Pix);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   Console.WriteLine(Product);
                                   Console.WriteLine("------------------------------------------------------------------------------------");
                                   break;
                              case 5:
                                   Console.WriteLine(E._("App_FinishProgram"));
                                   sucess = false;
                                   break;
                              default:
                                   Console.WriteLine(E._("Action_InvalidOption"));
                                   break;
                         }
                    }
               } while (sucess);

               Console.WriteLine(Product.OrderPreparing());
               Product.OrderDelivered();

               Console.Clear();
               Console.WriteLine("------------------------------------------------------------------------------------");
               Console.WriteLine(Product);
               Console.WriteLine("------------------------------------------------------------------------------------");
          }
     }
}
