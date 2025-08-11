using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TestDynamicMapping.Services
{
    public interface IDynamicMethodInvoker
    {
        object InvokeMethod(MethodInfo method, object instance, params object[] parameters);

    }
}
