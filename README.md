# ERICK ROSSINE — BlankillTheDev

## Sobre o projeto

A ideia deste projeto foi criar um sistema simples de pedidos para uma **lanchonete fictícia**.

A ideia inicial foi inspirada por IA, porém **todo o desenvolvimento do projeto foi feito por mim desde o início**, utilizando **Visual Studio 2022** e código próprio, com o objetivo principal de **estudo e prática em C#**.

Este projeto **não foi otimizado**, e quando falo em otimização me refiro à organização e simplificação do código. Algumas melhorias poderiam ser feitas, como deixar o código mais minimalista ou até integrar com um banco de dados como **MySQL** ou **PostgreSQL**.

No entanto, por se tratar de um **projeto de console voltado apenas para aprendizado**, não vi necessidade de integrar banco de dados, já que não é um projeto real ou comercial. O foco foi praticar conceitos vistos em um curso de **C# puro** e aplicar ideias que são utilizadas em projetos reais.

---

## Conceitos praticados no projeto

### Tradução de idioma com Resources e CultureInfo

Foi implementado um sistema simples de tradução utilizando arquivos **.resx** e **CultureInfo**.

Os arquivos de idioma ficam na pasta `Language`, onde são armazenados os arquivos de resources:

- `Resources.resx / Resources.pt-BR.resx` → Idioma padrão (Português)
- `Resources.en.resx` → Idioma em Inglês

Exemplo de definição no arquivo **.resx**:

```xml
<data name="OrderStatus_Canceled" xml:space="preserve">
  <value>Pedido Cancelado</value>
  <comment>Tradução Português</comment>
</data>

<data name="OrderStatus_Canceled" xml:space="preserve">
  <value>Canceled</value>
  <comment>English translation</comment>
</data>
```

---

### Uso de ResourceManager no C#

```csharp
Console.WriteLine($"Status: {E._("OrderStatus_Canceled")}");
```

```csharp
namespace ProjectTypeNumbers.Domain.Enums
{
    internal class E
    {
        public static string _(string key)
        {
            return Resources.ResourceManager.GetString(key) ?? key;
        }
    }
}
```

---

### Uso de Dictionary com Tuplas

```csharp
internal static readonly Dictionary<string, (int Id, decimal Price)> ProductInfo =
    new Dictionary<string, (int, decimal)>
{
    { "Hambúrguer", (8948002, 25.00m) },
    { "X-tudo", (897098, 32.00m) },
    { "Misto Quente", (777889, 12.00m) },
    { "Arroz e Feijão", (5321990, 15.00m) },
    { "Salada", (1677002, 8.00m) },
    { "Coxinha", (2349900, 8.50m) },
    { "Pastel", (1233879, 5.50m) },
    { "Caldo de Cana", (1233879, 2.50m) },
    { "Refrigerante", (2015007, 12.50m) },
    { "Água", (1233879, 2.00m) }
};
```

---

### Enumerações com atributo Description

```csharp
internal enum OrderStatus : int
{
    [Description("OrderStatus_Canceled")]
    Canceled = 0,

    [Description("OrderStatus_Pending")]
    Pending = 1,

    [Description("OrderStatus_Preparing")]
    Preparing = 2,

    [Description("OrderStatus_Ready")]
    Ready = 3,

    [Description("OrderStatus_Delivered")]
    Delivered = 4
}
```

```csharp
internal enum PaymentType
{
    [Description("Money")]
    Money = 0,

    [Description("CreditCard")]
    CreditCard = 1,

    [Description("DebitCard")]
    DebitCard = 2,

    [Description("Pix")]
    Pix = 3
}
```

---

## Observações finais

Este projeto tem como objetivo **exclusivamente o aprendizado**. Ele serviu para praticar conceitos importantes do C#, como:

- Enumerações
- Atributos (`Description`)
- Dicionários e tuplas
- Internacionalização com `.resx`
- Organização básica de domínio

## Usei bastante Coisa Switch Metodos Classes Etc.
## Eu fiz muitos Projetos no Console Porém Irei Apenas Colocar alguns no Portifolio
## Projeto Desenvolvido por Erick Rossine - blankillthedev

