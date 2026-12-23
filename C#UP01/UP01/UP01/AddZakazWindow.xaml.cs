using up01.Models;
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
using System.Windows.Shapes;

namespace up01
{
    /// <summary>
    /// Логика взаимодействия для AddZakazWindow.xaml
    /// </summary>
    public partial class AddZakazWindow : Window
    {
        List<User> users = new List<User>();

        User currentUser = new User();

        public AddZakazWindow(User currentUser)
        {
            InitializeComponent();

            this.currentUser = currentUser;

            using(DBContext db = new DBContext())
            {
                users = db.Users.Where(w => w.RoleId == 3).ToList();
            }

            Clients.Items.Clear();
            foreach (User u in users)
            {
                // Выводим ФИО клиента в список
                Clients.Items.Add($"{u.Familia} {u.Imya} {u.Otchestvo}");
            }
        }

        private void AddZakaz_btn_Click(object sender, RoutedEventArgs e)
        {
            if (Clients.SelectedIndex > -1)
            {
                // Получаем выбранного клиента
                User selectedClient = users[Clients.SelectedIndex];

                Zakaz newZakaz = new Zakaz();
                newZakaz.ClientId = selectedClient.Id;
                newZakaz.DateAndTimeStart = DateTime.Now;
                newZakaz.Sum = 0; 
                newZakaz.StatusId = 2; 

                using(DBContext db = new DBContext())
                {
                    db.Zakazs.Add(newZakaz);
                    db.SaveChanges();
                }

                AdminCatalogWindow acw = new AdminCatalogWindow(selectedClient, newZakaz, currentUser);
                acw.ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("Необходимо выбрать клиена", "Создание заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
