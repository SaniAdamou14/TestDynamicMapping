using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TestDynamicMapping.Services;
using TestDynamicMapping.ViewModels;

namespace TestDynamicMapping
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Initialisation des services et du ViewModel
            var apiService = new ApiServices();
            var methodInvoker = new DynamicMethodInvoker();
            DataContext = new MainViewModel(apiService, methodInvoker);
        }
    }
}