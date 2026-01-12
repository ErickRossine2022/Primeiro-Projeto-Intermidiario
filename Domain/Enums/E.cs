using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectTypeNumbers.Language;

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
