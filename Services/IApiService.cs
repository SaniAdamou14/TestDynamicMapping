using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TestDynamicMapping.Services
{
    public interface IApiService
    {
        // Simule la récupération des MethodInfo à partir d'une API
        Task<IEnumerable<MethodInfo>> GetSourceMethodsAsync();
    }
}
