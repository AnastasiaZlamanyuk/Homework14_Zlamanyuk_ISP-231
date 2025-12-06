using System.Windows;
using System.Windows.Controls;

namespace Homework14_Zlamanyuk_ISP_231
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string user = username.Text;
            string pas = Password.Password;
            if (user == "student" && pas == "pass123")
            {
                MessageBox.Show($"Добро пожаловать, {user}!");
                username.Text = "";
                Password.Password = "";
            }
            else
            {
                MessageBox.Show("Неверные данные");
            }
        }
    }
}
