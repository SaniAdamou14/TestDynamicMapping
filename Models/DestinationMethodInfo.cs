using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TestDynamicMapping.Models
{
    public class DestinationMethodInfo
    {
        public string Name { get; set; }
        public ParameterInfo[] Parameters { get; set; }
        public MethodInfo Method { get; set; } // Référence à la MethodInfo réelle

        public string DisplayName
        {
            get
            {
                if (Parameters == null || Parameters.Length == 0)
                {
                    return $"Internal.{Name}()";
                }
                var paramNames = string.Join(", ", Parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"));
                return $"Internal.{Name}({paramNames})";
            }
        }

    }
}
