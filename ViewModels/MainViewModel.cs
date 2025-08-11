using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TestDynamicMapping.Models;
using TestDynamicMapping.Services;

namespace TestDynamicMapping.ViewModels
{
    public partial class MainViewModel:ObservableObject
    {
        private readonly IApiService _apiService;
        private readonly IDynamicMethodInvoker _methodInvoker;
        private readonly object _destinationMethodsInstance; // Instance des méthodes de destination

        [ObservableProperty]
        private ObservableCollection<SourceMethodInfo> _sourceMethods;


        private SourceMethodInfo _selectedSourceMethod = new();
        [ObservableProperty]

        private DestinationMethodInfo _destionantionMetod = new();


        public SourceMethodInfo SelectedSourceMethod
        {
            get { return _selectedSourceMethod; }
            set { _selectedSourceMethod = value;
                SourceMethod(); }
        }

        [ObservableProperty]
        private string _consoleOutput; // Pour afficher les résultats

        public MainViewModel(IApiService apiService, IDynamicMethodInvoker methodInvoker)
        {
            _apiService = apiService;
            _methodInvoker = methodInvoker;
            _sourceMethods = new ObservableCollection<SourceMethodInfo>();
            _consoleOutput = string.Empty;

            // Initialiser l'instance qui contient nos méthodes de destination
            _destinationMethodsInstance = new DestinationMethods();

            LoadSourceMethodsCommand = new AsyncRelayCommand(LoadSourceMethodsAsync);
            MapAndInvokeMethodCommand = new AsyncRelayCommand(MapAndInvokeMethodAsync, CanMapAndInvokeMethod);
            LoadSourceMethodsAsync();
        }

        // Commande pour charger les méthodes source
        public IAsyncRelayCommand LoadSourceMethodsCommand { get; }

        private async Task LoadSourceMethodsAsync()
        {
            ConsoleOutput += "Chargement des méthodes source...\n";
            try
            {
                var methods = await _apiService.GetSourceMethodsAsync();
                SourceMethods.Clear();
                foreach (var methodInfo in methods)
                {
                    SourceMethods.Add(new SourceMethodInfo
                    {
                        Name = methodInfo.Name,
                        Parameters = methodInfo.GetParameters(),
                        Method = methodInfo
                    });
                }

                ConsoleOutput += $"{SourceMethods.Count} méthodes source chargées.\n";
            }
            catch (Exception ex)
            {
                ConsoleOutput += $"Erreur lors du chargement des méthodes source : {ex.Message}\n";
            }
        }

        // Commande pour mapper et invoquer une méthode
        public IAsyncRelayCommand MapAndInvokeMethodCommand { get; }

        private bool CanMapAndInvokeMethod() => SelectedSourceMethod != null;
        private void SourceMethod()
        {
            if (SelectedSourceMethod != null)
            {
                try
                {
                    DestionantionMetod = new()
                    {
                        Name = SelectedSourceMethod.DisplayName,
                        Parameters = SelectedSourceMethod.Parameters
                    };
                }
                catch (Exception  ex)
                {

                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async Task MapAndInvokeMethodAsync()
        {
            if (SelectedSourceMethod == null) return;

            ConsoleOutput += $"\nAttempting to map and invoke: {SelectedSourceMethod.DisplayName}\n";

            try
            {
                DestionantionMetod = new()
                {
                  Name = SelectedSourceMethod.DisplayName,
                  Parameters = SelectedSourceMethod.Parameters
                };
               


                //// 1. Déterminer la signature de la méthode source
                //var sourceParams = SelectedSourceMethod.Parameters;

                //// 2. Trouver la méthode de destination la plus appropriée
                //// Pour simplifier, nous allons chercher une méthode par son nom
                //// ou par le nombre et les types de ses paramètres.
                //// Ici, nous simulerons des mappings simples.

                //MethodInfo destinationMethod = null;
                //object[] parametersToPass = null;

                //if (SelectedSourceMethod.Name == "MyApiMethodNoParams")
                //{
                //    destinationMethod = typeof(DestinationMethods).GetMethod("HandleNoParams");
                //    parametersToPass = new object[] { };
                //}
                //else if (SelectedSourceMethod.Name == "MyApiMethodWithOneParam" && sourceParams.Length == 1 && sourceParams[0].ParameterType == typeof(string))
                //{
                //    destinationMethod = typeof(DestinationMethods).GetMethod("HandleOneStringParam");
                //    // Pour le cas d'utilisation, nous passons une valeur de test
                //    parametersToPass = new object[] { "Test message from UI" };
                //}
                //else if (SelectedSourceMethod.Name == "MyApiMethodWithTwoParams" && sourceParams.Length == 2 && sourceParams[0].ParameterType == typeof(int) && sourceParams[1].ParameterType == typeof(int))
                //{
                //    destinationMethod = typeof(DestinationMethods).GetMethod("HandleTwoIntParams");
                //    // Pour le cas d'utilisation, nous passons des valeurs de test
                //    parametersToPass = new object[] { 10, 20 };
                //}
                //else if (SelectedSourceMethod.Name == "MyApiMethodWithComplexParam" && sourceParams.Length == 1 && sourceParams[0].ParameterType == typeof(List<string>))
                //{
                //    destinationMethod = typeof(DestinationMethods).GetMethod("HandleComplexListParam");
                //    parametersToPass = new object[] { new List<string> { "Item A", "Item B", "Item C" } };
                //}
                //else
                //{
                //    ConsoleOutput += "Aucune méthode de destination correspondante trouvée ou gestion des paramètres non implémentée pour cette signature.\n";
                //    return;
                //}

                //if (destinationMethod != null)
                //{
                //    // 3. Invoquer la méthode de destination
                //    ConsoleOutput += $"Invoquant la méthode de destination: {destinationMethod.Name}...\n";
                //    var result = _methodInvoker.InvokeMethod(destinationMethod, _destinationMethodsInstance, parametersToPass);

                //    if (destinationMethod.ReturnType != typeof(void))
                //    {
                //        ConsoleOutput += $"Résultat de l'invocation: {result}\n";
                //    }
                //    ConsoleOutput += "Invocation réussie.\n";
                //}
                //else
                //{
                //    ConsoleOutput += "La méthode de destination n'a pas été trouvée.\n";
                //}
            }
            catch (Exception ex)
            {
                ConsoleOutput += $"Erreur lors de l'invocation: {ex.Message}\n";
                // En cas d'erreur de paramètre, par exemple, une InvalidCastException
                if (ex.InnerException != null)
                {
                    ConsoleOutput += $"Inner Exception: {ex.InnerException.Message}\n";
                }
            }
        }
    }

    // Classe simulant nos méthodes de destination
    // En production, ces méthodes pourraient être dans des services, des handlers, etc.
    public class DestinationMethods
    {
        public void HandleNoParams()
        {
            MessageBox.Show("Destination Method: HandleNoParams called!");
            Console.WriteLine("Destination Method: HandleNoParams called!");
        }

        public void HandleOneStringParam(string value)
        {
            MessageBox.Show($"Destination Method: HandleOneStringParam called with: {value}");
            Console.WriteLine($"Destination Method: HandleOneStringParam called with: {value}");
        }

        public int HandleTwoIntParams(int a, int b)
        {
            var sum = a + b;
            MessageBox.Show($"Destination Method: HandleTwoIntParams called with: {a}, {b}. Sum: {sum}");
            Console.WriteLine($"Destination Method: HandleTwoIntParams called with: {a}, {b}. Sum: {sum}");
            return sum;
        }

        public void HandleComplexListParam(List<string> items)
        {
            MessageBox.Show($"Destination Method: HandleComplexListParam called with {items.Count} items.");
            Console.WriteLine($"Destination Method: HandleComplexListParam called with {items.Count} items.");
            foreach (var item in items)
            {
                Console.WriteLine($"- Destination received: {item}");
            }
        }

        // Vous pourriez avoir une méthode générique si les types de paramètres sont très variables
        // public void HandleDynamicParams(params object[] parameters) { ... }
    }
}
