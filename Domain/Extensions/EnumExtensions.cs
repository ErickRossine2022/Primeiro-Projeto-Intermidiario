using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ProjectTypeNumbers.Language;

namespace ProjectTypeNumbers.Domain.Extensions
{
    // Classe de extensão para enums
    public static class EnumExtensions
    {
        // Dicionário estático usado como cache para armazenar
        // a descrição já resolvida de cada Enum
        private static readonly Dictionary<Enum, string> _cache = new();


        // Método de extensão que retorna a descrição de um Enum
        public static string GetDescription(this Enum value)
        {
            // Verifica se o valor já está em cache
            if (_cache.TryGetValue(value, out var text))
                return text;

            // Obtém o campo do Enum via Reflection
            var field = value.GetType().GetField(value.ToString());

            // Obtém o atributo DescriptionAttribute, se existir
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();

            // Busca a descrição no ResourceManager (tradução),
            // caso contrário usa o valor padrão do Enum

            text = Resources.ResourceManager.GetString(attribute?.Description ?? value.ToString())
                   ?? value.ToString();

            // Armazena o resultado no cache
            _cache[value] = text;
            return text;
        }

    }
}
