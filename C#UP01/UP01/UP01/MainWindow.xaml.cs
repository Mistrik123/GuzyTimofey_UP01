using System.Data;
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
using up01.Models;

namespace up01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List <User> users = new List<User>();

        public MainWindow()
        {
            InitializeComponent();

            using (DBContext db = new DBContext())
            {
                users = db.Users.ToList();
            }
        }

        private void Vhod_btn_Click(object sender, RoutedEventArgs e)
        {
            if (LoginBox.Text != "")
            {
                User currentUser;
                using (DBContext db = new DBContext())
                {
                    currentUser = db.Users.FirstOrDefault(f => f.Login == LoginBox.Text);
                }

                if (currentUser != null)
                {
                    switch (currentUser.RoleId)
                    {
                        case 1:
                            MessageBox.Show("Успешный вход как администратор", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                            ZakaziWindow adm = new ZakaziWindow(currentUser);
                            adm.Show();
                            Close();
                            break;
                        case 2:
                            MessageBox.Show("Успешный вход как менеджер", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                            ZakaziWindow men = new ZakaziWindow(currentUser);
                            men.Show();
                            Close();
                            break;
                        case 3:
                            MessageBox.Show("Успешный вход", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                            CatalogWindow cw = new CatalogWindow(currentUser);
                            cw.Show();
                            Close();
                            break;
                    }
                }
                else
                    MessageBox.Show("Пользователя с таким логином не существует", "Вход", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
                MessageBox.Show("Введите логин", "Вход", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void Gost_btn_Click(object sender, RoutedEventArgs e)
        {
            CatalogWindow cw = new CatalogWindow(null);
            cw.Show();
            Close();
        }
    }
}