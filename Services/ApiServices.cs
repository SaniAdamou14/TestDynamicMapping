using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TestDynamicMapping.Services
{
    public class ApiServices:IApiService
    {
        // Classe de test pour simuler des méthodes d'API
        public class MyApiMethods
        {
            public void MyApiMethodNoParams()
            {
                Console.WriteLine("MyApiMethodNoParams called!");
            }

            public void MyApiMethodWithOneParam(string message)
            {
                Console.WriteLine($"MyApiMethodWithOneParam called with: {message}");
            }

            public int MyApiMethodWithTwoParams(int num1, int num2)
            {
                Console.WriteLine($"MyApiMethodWithTwoParams called with: {num1}, {num2}");
                return num1 + num2;
            }

            public void MyApiMethodWithComplexParam(List<string> items)
            {
                Console.WriteLine($"MyApiMethodWithComplexParam called with {items.Count} items.");
                foreach (var item in items)
                {
                    Console.WriteLine($"- {item}");
                }
            }
        }

        public async Task<IEnumerable<MethodInfo>> GetSourceMethodsAsync()
        {
            await Task.Delay(500); // Simule un délai réseau

            // Utilise la réflexion pour obtenir les méthodes de la classe MyApiMethods
            var methods = typeof(MyApiMethods)
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => !m.IsSpecialName); // Exclut les accesseurs de propriétés, etc.

            return methods;
        }
    }
}
