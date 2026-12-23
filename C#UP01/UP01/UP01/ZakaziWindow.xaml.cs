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
    /// Логика взаимодействия для ZakaziWindow.xaml
    /// </summary>
    public partial class ZakaziWindow : Window
    {
        List<Zakaz> zakazs = new List<Zakaz>();
        List<SostavZakaz> sostavZakaz = new List<SostavZakaz>();
        User currentUser = new User();

        public ZakaziWindow(User currentUser)
        {
            InitializeComponent();
            this.currentUser = currentUser;
            LoadedZakazi();

            if (currentUser.RoleId == 1)
            {
                EditPanel.Visibility = Visibility.Visible;
                AddZakaz.Visibility = Visibility.Visible;
            }
            else
            {
                EditPanel.Visibility = Visibility.Collapsed;
                AddZakaz.Visibility = Visibility.Visible;
            }
        }

        private void LoadedZakazi()
        {

            Zakaz_ListBox.Items.Clear();
            SostavZakaza_ListBox.Items.Clear();

            List<Status> statusList = new List<Status>();
            List<User> userList = new List<User>();

            using (DBContext db = new DBContext())
            {
                zakazs = db.Zakazs.Where(w => w.StatusId != 1).ToList();

                statusList = db.Statuses.ToList();
                userList = db.Users.ToList();
            }

            foreach (Zakaz z in zakazs)
            {
                WrapPanel mainPanel = new WrapPanel();
                mainPanel.Margin = new Thickness(5);

                var status = statusList.FirstOrDefault(s => s.Id == z.StatusId);
                var client = userList.FirstOrDefault(u => u.Id == z.ClientId);

                TextBlock inform = new TextBlock();
                inform.TextWrapping = TextWrapping.Wrap;
                inform.Width = 250;

                string clientName = $"{client?.Familia} {client?.Imya} {client?.Otchestvo}";
                string statusName = status.Name;

                inform.Text = $"Заказ №{z.Id}\n" + $"Дата: {z.DateAndTimeStart:dd.MM.yyyy HH:mm}\n"
                    + $"Клиент: {clientName}\n" + $"Статус: {statusName}\n" + $"Сумма: {z.Sum:F2} руб.";

                mainPanel.Children.Add(inform);
                Zakaz_ListBox.Items.Add(mainPanel);
            }
        }

        private void LoadedSostavZakaz(Zakaz currentZakaz)
        {
            SostavZakaza_ListBox.Items.Clear();

            List<SostavZakaz> items;
            List<Razmer> razmers;
            List<Tovar> tovars;
            List<Proizvodstvo> proizvodstvos;

            using (DBContext db = new DBContext())
            {
                items = db.SostavZakazs
                    .Where(s => s.ZakazId == currentZakaz.Id)
                    .ToList();

                razmers = db.Razmers.ToList();
                tovars = db.Tovars.ToList();
                proizvodstvos = db.Proizvodstvos.ToList();
            }

            // В списке храним только позиции, которые отобразили на экране
            sostavZakaz.Clear();

            foreach (SostavZakaz sostav in items)
            {
                Tovar tovar = tovars.FirstOrDefault(t => t.Id == sostav.TovarId);
                Razmer razmer = razmers.FirstOrDefault(r => r.Id == sostav.RazmerId);

                if (tovar == null)
                {
                    continue;
                }

                Proizvodstvo proizvodstvo = proizvodstvos
                    .FirstOrDefault(p => p.Id == tovar.ProizvodstvoId);

                string proizvodstvoName = proizvodstvo?.Name ?? "Не указано";
                string razmerName = razmer?.Name?.Trim() ?? "Не указан";

                decimal itemSum = tovar.Stoimost * sostav.Kolichestvo;

                WrapPanel mainPanel = new WrapPanel();
                mainPanel.Margin = new Thickness(5);

                string basePath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..", "..", "..", "Images", "Tovari"));

                string imageName = string.IsNullOrWhiteSpace(tovar.Image)? "picture.png": System.IO.Path.GetFileName(tovar.Image);

                string fullPath = System.IO.Path.Combine(basePath, imageName);

                if (!System.IO.File.Exists(fullPath))
                {
                    fullPath = System.IO.Path.Combine(basePath, "picture.png");
                }

                // Если картинку загрузить не удалось, текст товара всё равно покажется
                if (System.IO.File.Exists(fullPath))
                {
                    try
                    {
                        Image img = new Image();
                        img.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                        img.Width = 60;
                        img.Margin = new Thickness(5, 5, 15, 5);

                        mainPanel.Children.Add(img);
                    }
                    catch (Exception)
                    {
                        // Продолжаем вывод позиции без изображения
                    }
                }

                TextBlock inform = new TextBlock();
                inform.TextWrapping = TextWrapping.Wrap;
                inform.Width = 350;
                inform.VerticalAlignment = VerticalAlignment.Center;

                inform.Text =
                    $"{tovar.Name}\n" +
                    $"Производство: {proizvodstvoName}\n" +
                    $"Размер: {razmerName}\n" +
                    $"Цена за единицу: {tovar.Stoimost:F2} руб.\n" +
                    $"Количество: {sostav.Kolichestvo} шт.\n" +
                    $"Сумма: {itemSum:F2} руб.";

                mainPanel.Children.Add(inform);

                sostavZakaz.Add(sostav);
                SostavZakaza_ListBox.Items.Add(mainPanel);
            }
        }

        private void RecalcSum(Zakaz currentZ)
        {
            decimal total = 0;

            using (DBContext db = new DBContext())
            {
                List<SostavZakaz> items = db.SostavZakazs.Where(s => s.ZakazId == currentZ.Id).ToList();

                foreach (var item in items)
                {
                    var t = db.Tovars.FirstOrDefault(x => x.Id == item.TovarId);
                    if (t != null)
                    {
                        total += t.Stoimost * item.Kolichestvo;
                    }
                }

                // Находим заказ в текущем контексте БД и обновляем
                var dbZakaz = db.Zakazs.FirstOrDefault(z => z.Id == currentZ.Id);
                if (dbZakaz != null)
                {
                    dbZakaz.Sum = total;
                    currentZ.Sum = total;
                    db.SaveChanges();
                }
            }
        }

        private void Zakaz_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Zakaz_ListBox.SelectedIndex > -1)
            {
                Zakaz selectedZakaz = zakazs[Zakaz_ListBox.SelectedIndex];
                LoadedSostavZakaz(selectedZakaz);
            }
            else
            {
                SostavZakaza_ListBox.Items.Clear();
            }
        }

        private void AddTovar_btn_Click(object sender, RoutedEventArgs e)
        {
            if (Zakaz_ListBox.SelectedIndex > -1)
            {
                Zakaz selectedZakaz = zakazs[Zakaz_ListBox.SelectedIndex];
                User selectedClient;

                using(DBContext db = new DBContext())
                {
                    selectedClient = db.Users.FirstOrDefault(u => u.Id == selectedZakaz.ClientId);
                }

                AdminCatalogWindow acw = new AdminCatalogWindow(selectedClient, selectedZakaz, currentUser);

                acw.ShowDialog();
                LoadedZakazi();
            }
            else
            {
                MessageBox.Show("Сначала выберите заказ из списка!", "Добавление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow win = new MainWindow();
            win.Show();
            Close();
        }

        private void AddZakaz_Click(object sender, RoutedEventArgs e)
        {
            AddZakazWindow azw = new AddZakazWindow(currentUser);
            azw.ShowDialog();

            LoadedZakazi();

        }

        private void EditKolichestvo_btn_Click(object sender, RoutedEventArgs e)
        {
            if (SostavZakaza_ListBox.SelectedIndex > -1 && Zakaz_ListBox.SelectedIndex > -1)
            {
                Zakaz currentZakaz = zakazs[Zakaz_ListBox.SelectedIndex];
                SostavZakaz currentSostav = sostavZakaz[SostavZakaza_ListBox.SelectedIndex];

                if (!int.TryParse(Tovar_Kolicheatvo.Text, out int kolichestvo) || kolichestvo < 0)
                {
                    MessageBox.Show("Введенное количество должно быть числом", "Изменение количества", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    if (kolichestvo > 0)
                    {
                        using (DBContext db = new DBContext())
                        {
                            Tovar tovar = db.Tovars.FirstOrDefault(t => t.Id == currentSostav.TovarId);

                            if (tovar != null)
                            {
                                // Пересчет суммы заказа
                                currentSostav.Kolichestvo = kolichestvo;
                                db.SaveChanges();

                                RecalcSum(currentZakaz);

                                LoadedSostavZakaz(currentZakaz);
                                LoadedZakazi();
                                MessageBox.Show("Количество успешно изменено", "Изменение количества", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                    else
                    {
                        using(DBContext db = new DBContext())
                        {
                            var tovar = db.Tovars.FirstOrDefault(t => t.Id == currentSostav.TovarId);
                            if (tovar != null)
                            {
                                db.SostavZakazs.Remove(currentSostav);
                                db.SaveChanges();

                                RecalcSum(currentZakaz);

                                LoadedSostavZakaz(currentZakaz);
                                LoadedZakazi();
                                MessageBox.Show("Позиция удалена из заказа", "Изменение количества", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар в составе заказа для изменения", "Изменение количества", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteZakaz_btn_Click(object sender, RoutedEventArgs e)
        {
            if (Zakaz_ListBox.SelectedIndex > -1)
            {
                Zakaz currentZ = zakazs[Zakaz_ListBox.SelectedIndex];

                var result = MessageBox.Show($"Отменить заказ?", "Отмена заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using(DBContext db = new DBContext())
                    {
                        var itemsToRemove = db.SostavZakazs.Where(sz => sz.ZakazId == currentZ.Id).ToList();
                        db.SostavZakazs.RemoveRange(itemsToRemove);
                        db.Zakazs.Remove(currentZ);
                        db.SaveChanges();
                    }

                    MessageBox.Show("Заказ успешно отменен", "Отмена заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadedZakazi();
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ из списка для отмены", "Отмена заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
