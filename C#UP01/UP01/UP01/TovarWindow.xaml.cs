using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using up01.Models;

namespace up01
{
    public partial class TovarWindow : Window
    {
        private Tovar currentTovar;
        private User? currentUser;

        // Список размеров для выбранного товара
        private List<Razmer> currentRazmers = new List<Razmer>();

        public TovarWindow(Tovar tovar, User? user)
        {
            InitializeComponent();

            currentTovar = tovar;
            currentUser = user;

            if (currentUser == null)
            {
                OrderPanel.Visibility = Visibility.Collapsed;
            }

            try
            {
                LoadTovar();
                LoadImage();
                LoadRazmers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить данные товара.\n\n{ex.GetBaseException().Message}", "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);

                Add_Korzina_btn.IsEnabled = false;
            }
        }

        private void LoadTovar()
        {
            Tovar_name.Content = currentTovar.Name;
            Tovar_opisanie.Text = currentTovar.Opisanie;
            Tovar_sostav.Text = currentTovar.Sostav;
            Tovar_stoimost.Content = currentTovar.Stoimost.ToString("F2") + " руб.";

            using (DBContext db = new DBContext())
            {
                Subcategory category = db.Subcategories
                    .FirstOrDefault(s => s.Id == currentTovar.SubcategoryId);

                Proizvodstvo proizvodstvo = db.Proizvodstvos
                    .FirstOrDefault(p => p.Id == currentTovar.ProizvodstvoId);

                Tovar_category.Content = category?.Name ?? "Не указана";
                Tovar_proizvodstvo.Content = proizvodstvo?.Name ?? "Не указано";
            }
        }

        private void LoadImage()
        {
            string basePath = Path.GetFullPath(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Images", "Tovari"));

            string imageName = string.IsNullOrWhiteSpace(currentTovar.Image)? "picture.png": Path.GetFileName(currentTovar.Image);

            string fullPath = Path.Combine(basePath, imageName);

            // Если изображения товара нет, используем заглушку
            if (!File.Exists(fullPath))
            {
                fullPath = Path.Combine(basePath, "picture.png");
            }

            if (File.Exists(fullPath))
            {
                img.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
            }
        }

        private void LoadRazmers()
        {
            tovar_razmer.Items.Clear();
            currentRazmers.Clear();

            using (DBContext db = new DBContext())
            {
                var razmers = db.PrihodTovars
                    .Where(p => p.TovarId == currentTovar.Id)
                    .Select(p => p.Razmer)
                    .Distinct()
                    .OrderBy(r => r.Name)
                    .ToList();

                foreach (Razmer razmer in razmers)
                {
                    int prihod = db.PrihodTovars
                        .Where(p => p.TovarId == currentTovar.Id && p.RazmerId == razmer.Id)
                        .Sum(p => (int?)p.Kolichestvo) ?? 0;

                    int rashod = db.SostavZakazs
                        .Where(s => s.TovarId == currentTovar.Id && s.RazmerId == razmer.Id)
                        .Sum(s => (int?)s.Kolichestvo) ?? 0;

                    int ostatok = prihod - rashod;

                    if (ostatok > 0)
                    {
                        currentRazmers.Add(razmer);
                        tovar_razmer.Items.Add(razmer.Name.Trim());
                    }
                }
            }

            if (currentRazmers.Count > 0)
            {
                tovar_razmer.IsEnabled = true;
                tovar_razmer.SelectedIndex = 0;
                Add_Korzina_btn.IsEnabled = currentUser != null;
            }
            else
            {
                tovar_razmer.Items.Add("Нет в наличии");
                tovar_razmer.IsEnabled = false;
                Add_Korzina_btn.IsEnabled = false;
            }
        }

        private void Add_Korzina_btn_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser == null)
                return;

            if (tovar_razmer.SelectedIndex < 0 ||
                tovar_razmer.SelectedIndex >= currentRazmers.Count)
            {
                MessageBox.Show("Выберите размер товара.", "Добавление в корзину", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TovarKolichestvo.Text, out int kolichestvo) || kolichestvo <= 0)
            {
                MessageBox.Show("Введите количество целым числом больше нуля.", "Добавление в корзину", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Razmer selectedRazmer = currentRazmers[tovar_razmer.SelectedIndex];

            try
            {
                using (DBContext db = new DBContext())
                using (var transaction = db.Database.BeginTransaction())
                {
                    int prihod = db.PrihodTovars
                        .Where(pt => pt.TovarId == currentTovar.Id && pt.RazmerId == selectedRazmer.Id)
                        .Sum(pt => (int?)pt.Kolichestvo) ?? 0;

                    int rashod = db.SostavZakazs
                        .Where(sz => sz.TovarId == currentTovar.Id && sz.RazmerId == selectedRazmer.Id)
                        .Sum(sz => (int?)sz.Kolichestvo) ?? 0;

                    int ostatok = prihod - rashod;

                    if (kolichestvo > ostatok)
                    {
                        MessageBox.Show(
                            $"На складе недостаточно товара.\nДоступно: {Math.Max(0, ostatok)} шт.","Добавление в корзину", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Ищем незавершённый заказ текущего пользователя
                    Zakaz currentZakaz = db.Zakazs.FirstOrDefault(z => z.ClientId == currentUser.Id && z.StatusId == 1);

                    if (currentZakaz == null)
                    {
                        currentZakaz = new Zakaz();
                        currentZakaz.ClientId = currentUser.Id;
                        currentZakaz.StatusId = 1;
                        currentZakaz.DateAndTimeStart = DateTime.Now;
                        currentZakaz.Sum = 0;

                        db.Zakazs.Add(currentZakaz);
                        db.SaveChanges();
                    }

                    SostavZakaz existingItem = db.SostavZakazs.FirstOrDefault(sz =>
                        sz.ZakazId == currentZakaz.Id &&
                        sz.TovarId == currentTovar.Id &&
                        sz.RazmerId == selectedRazmer.Id);

                    if (existingItem != null)
                    {
                        existingItem.Kolichestvo += kolichestvo;
                    }
                    else
                    {
                        SostavZakaz newSostav = new SostavZakaz();
                        newSostav.ZakazId = currentZakaz.Id;
                        newSostav.TovarId = currentTovar.Id;
                        newSostav.RazmerId = selectedRazmer.Id;
                        newSostav.Kolichestvo = kolichestvo;

                        db.SostavZakazs.Add(newSostav);
                    }

                    // Сначала сохраняем позицию, затем пересчитываем сумму
                    db.SaveChanges();

                    decimal summa = (
                        from sostav in db.SostavZakazs
                        join tovar in db.Tovars on sostav.TovarId equals tovar.Id
                        where sostav.ZakazId == currentZakaz.Id
                        select (decimal?)(tovar.Stoimost * sostav.Kolichestvo)
                    ).Sum() ?? 0;

                    currentZakaz.Sum = summa;

                    db.SaveChanges();
                    transaction.Commit();
                }

                MessageBox.Show($"Товар добавлен в корзину.\nРазмер: {selectedRazmer.Name}\nКоличество: {kolichestvo} шт.", "Добавление в корзину", MessageBoxButton.OK, MessageBoxImage.Information);

                TovarKolichestvo.Text = "1";
                LoadRazmers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось добавить товар в корзину.\n\n{ex.GetBaseException().Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}