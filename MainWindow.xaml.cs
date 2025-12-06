using System.Windows;

namespace Homework14_Zlamanyuk_ISP_231
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new LoginView();
        }
    }
}