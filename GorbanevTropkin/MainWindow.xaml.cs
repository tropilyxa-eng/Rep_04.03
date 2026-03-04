using GorbanevTropkin.Class;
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

namespace GorbanevTropkin
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var users = DB.db.Polzovateli.ToList();

            string login = LoginTextBox.Text.Trim();
            string pass = PasswordBox.Text.Trim();

            string toThrow;

            bool FounUser = false;
            foreach (var user in users) 
            {
                if (user.Логин == login && user.Пароль == pass)
                {
                    toThrow = user.ФИО;
                    UserWin open = new UserWin(toThrow);
                    
                    MessageBox.Show(user.ФИО+"\n"+user.Роль, "Добро пожаловать!", MessageBoxButton.OK, MessageBoxImage.Information);
                    FounUser = true;
                    this.Hide();
                    open.Show();
                    break;
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
