using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TestDynamicMapping.Services
{
    public class DynamicMethodInvoker: IDynamicMethodInvoker
    {

        public object InvokeMethod(MethodInfo method, object instance, params object[] parameters)
        {
            // Gérer les cas où l'instance est null (méthodes statiques)
            return method.Invoke(instance, parameters);
        }
    }
}
