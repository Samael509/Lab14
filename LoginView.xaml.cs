using System.Windows;
using System.Windows.Controls;


namespace Lab14
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if(username == "student" && password == "pass123")
            {
                MessageBox.Show($"добро пожаловать, {username}", "успех");
                UsernameTextBox.Clear();
                PasswordBox.Clear();
            }
            else
            {
                MessageBox.Show("неверные данные", "error");
            }
        }
    }
}
