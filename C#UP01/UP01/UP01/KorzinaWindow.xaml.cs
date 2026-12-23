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
    /// Логика взаимодействия для KorzinaWindow.xaml
    /// </summary>
    public partial class KorzinaWindow : Window
    {
        List<SostavZakaz> sostavZakazs = new List<SostavZakaz>();

        User currentUser = new User();

        Zakaz currentZakaz = new Zakaz();

        public KorzinaWindow(User currentUser)
        {
            InitializeComponent();

            this.currentUser = currentUser;

            using (DBContext db = new DBContext())
            {
                currentZakaz = db.Zakazs.FirstOrDefault(f => f.ClientId == currentUser.Id && f.StatusId == 1);
            }

            LoadKorzina();
        }

        private void LoadKorzina()
        {
            Korzina_ListBox.Items.Clear();
            SumZakaz.Content = "0,00 руб.";

            Tovar_Name.Text = "";
            Tovar_Kolichestvo.Text = "";

            if (currentZakaz != null)
            {
                decimal summaZakaza = 0;
                List<Tovar> allTovari = new List<Tovar>();
                List<Razmer> allRazmeri = new List<Razmer>();

                using (DBContext db = new DBContext())
                {
                    sostavZakazs = db.SostavZakazs.Where(w => w.ZakazId == currentZakaz.Id).ToList();
                    allTovari = db.Tovars.ToList();
                    allRazmeri = db.Razmers.ToList();
                }

                foreach (SostavZakaz sostav in sostavZakazs)
                {
                    // Получаем данные о товаре из БД
                    var tovar = allTovari.FirstOrDefault(t => t.Id == sostav.TovarId);

                    if (tovar != null)
                    {
                        WrapPanel mainPanel = new WrapPanel();
                        mainPanel.Margin = new Thickness(5);

                        // Картинка
                        string basePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Images", "Tovari");
                        string fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(basePath, tovar.Image));

                        if (!System.IO.File.Exists(fullPath))
                        {
                            fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(basePath, "picture.png"));
                        }

                        Image img = new Image();
                        img.Source = new BitmapImage(new Uri(fullPath, UriKind.Relative));
                        img.Width = 100;
                        img.Margin = new Thickness(10);

                        var razmer = allRazmeri.FirstOrDefault(r => r.Id == sostav.RazmerId);
                        TextBlock inform = new TextBlock();
                        inform.TextWrapping = TextWrapping.Wrap;
                        inform.Width = 150;
                        inform.VerticalAlignment = VerticalAlignment.Center;
                        inform.Text = $"{tovar.Name}\nРазмер: {razmer.Name}\nКол-во: {sostav.Kolichestvo} шт.";

                        //сумма
                        decimal itemSum = tovar.Stoimost * sostav.Kolichestvo;

                        //Прибавляем к общей сумме заказа
                        summaZakaza += itemSum;

                        Label stoimost = new Label();
                        stoimost.Content = itemSum.ToString("F2") + " руб.";
                        stoimost.FontSize = 16;
                        stoimost.FontWeight = FontWeights.Bold;
                        stoimost.Margin = new Thickness(10, 0, 0, 0);
                        stoimost.VerticalAlignment = VerticalAlignment.Center;

                        mainPanel.Children.Add(img);
                        mainPanel.Children.Add(inform);
                        mainPanel.Children.Add(stoimost);

                        Korzina_ListBox.Items.Add(mainPanel);
                    }
                }

                SumZakaz.Content = summaZakaza.ToString("F2") + " руб.";

                // Обновляем сумму в самом заказе
                using (DBContext db = new DBContext())
                {
                    db.Zakazs.FirstOrDefault(f => f.Id == currentZakaz.Id).Sum = summaZakaza;
                    db.SaveChanges();
                }
            }
        }

        private void Next_btn_Click(object sender, RoutedEventArgs e)
        {
            if (currentZakaz != null)
            {
                using (DBContext db = new DBContext())
                {
                    db.Zakazs.FirstOrDefault(f => f.Id == currentZakaz.Id).StatusId = 2;
                    db.SaveChanges();
                }

                MessageBox.Show("Заказ успешно оформлен\n" + "Сумма заказа: " + SumZakaz.Content, "оформление заказа",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                CatalogWindow cw = new CatalogWindow(currentUser);
                cw.Show();
                this.Close();
            }
        }

        private void Clear_btn_Click(object sender, RoutedEventArgs e)
        {
            if (currentZakaz != null)
            {
                using (DBContext db = new DBContext())
                {
                    List<SostavZakaz> itemsToRemove = db.SostavZakazs.Where(sz => sz.ZakazId == currentZakaz.Id).ToList();
                    db.SostavZakazs.RemoveRange(itemsToRemove);
                    db.Zakazs.Remove(currentZakaz);

                    db.SaveChanges();
                }

                currentZakaz = null;

                LoadKorzina();
            }

            MessageBox.Show("Корзина полностью очищена", "Очистка корзины", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditKolichestvo_btn_Click(object sender, RoutedEventArgs e)
        {
            if (Korzina_ListBox.SelectedIndex > -1)
            {
                SostavZakaz current = sostavZakazs[Korzina_ListBox.SelectedIndex];

                if (!int.TryParse(Tovar_Kolichestvo.Text, out int newKolichestvo) || newKolichestvo < 0)
                {
                    MessageBox.Show("Количество должно быть числом", "Изменение количества", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    if (newKolichestvo > 0)
                    {
                        //изменение количества
                        int prihod = 0;
                        int rashod = 0;
                        using (DBContext db = new DBContext())
                        {
                            prihod = db.PrihodTovars.Where(pt => pt.TovarId == current.TovarId && pt.RazmerId == current.RazmerId).Sum(pt => pt.Kolichestvo);
                            rashod = db.SostavZakazs.Where(sz => sz.TovarId == current.TovarId && sz.RazmerId == current.RazmerId).Sum(sz => sz.Kolichestvo);
                        }

                        int raznitsa = prihod - (rashod - current.Kolichestvo);

                        if (newKolichestvo > raznitsa)
                        {
                            MessageBox.Show($"На складе недостаточно товара.\nМаксимально доступно: {raznitsa} шт.", "Изменение количества", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        else
                        {
                            using (DBContext db = new DBContext())
                            {
                                db.SostavZakazs.FirstOrDefault(f => f.Id == current.Id).Kolichestvo = newKolichestvo;
                                db.SaveChanges();
                            }
                            LoadKorzina();
                        }
                    }
                    else
                    {
                        int remainingItems = 0;

                        using (DBContext db = new DBContext())
                        {
                            db.SostavZakazs.Remove(current);
                            db.SaveChanges();

                            // Проверяе остались ли еще товары в этом заказе
                            remainingItems = db.SostavZakazs.Count(sz => sz.ZakazId == currentZakaz.Id);
                        }

                        if (remainingItems == 0)
                        {
                            // Если товаров не осталосьудаляем сам заказ
                            using (DBContext db = new DBContext())
                            {
                                db.Zakazs.Remove(currentZakaz);
                                db.SaveChanges();
                            }

                            currentZakaz = null;
                        }

                        MessageBox.Show("Товар удален из корзины", "Удаление товара", MessageBoxButton.OK, MessageBoxImage.Information);

                        LoadKorzina();
                    }
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите товар в списке", "Удаление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            CatalogWindow cw = new CatalogWindow(currentUser);
            cw.Show();
            Close();
        }

        private void Korzina_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Korzina_ListBox.SelectedIndex > -1)
            {
                SostavZakaz current = sostavZakazs[Korzina_ListBox.SelectedIndex];
                Tovar tovar;
                Razmer razmer;

                using(DBContext db = new DBContext())
                {
                    tovar = db.Tovars.FirstOrDefault(f => f.Id == current.TovarId);
                    razmer = db.Razmers.FirstOrDefault(f => f.Id == current.RazmerId);
                }

                Tovar_Name.Text = $"{tovar.Name} (Размер: {razmer.Name})";

                Tovar_Kolichestvo.Text = current.Kolichestvo.ToString();
            }
            else
            {
                // Если выделение снято или список пуст
                Tovar_Name.Text = "";
                Tovar_Kolichestvo.Text = "";
            }
        }
    }
}
