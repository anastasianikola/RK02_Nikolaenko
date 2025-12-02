using MovieCatalogApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RK02.Pages
{
    /// <summary>
    /// Логика взаимодействия для Autho.xaml
    /// </summary>
    public partial class Autho : Page
    {
        public Autho()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            var db = FakeDatabase.GetContext();

            var user = db.Users
                .FirstOrDefault(u => u.Username.Equals(login, StringComparison.OrdinalIgnoreCase)
                                  && u.Password == password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль!");
                return;
            }
 
            string roleName = "User";

            if (user.Role != null)
            {
                roleName = user.Role.Name;
            }
            else if (user.RoleId == 1) 
            {
                roleName = "Admin";
            }
            else if (user.RoleId == 2) 
            {
                roleName = "User";
            }
            
            switch (roleName)
            {
                case "Admin":
                    MessageBox.Show("Добро пожаловать, Администратор!");
                    NavigationService?.Navigate(new Admin());
                    break;

                case "User":
                    MessageBox.Show("Добро пожаловать, " + user.Username + "!");
                    NavigationService?.Navigate(new Client());
                    break;

                default:
                    MessageBox.Show("Добро пожаловать как гость!");
                    NavigationService?.Navigate(new Client());
                    break;
            }
        }
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вы вошли как гость");
            NavigationService.Navigate(new Guest());
        }
    }
}
