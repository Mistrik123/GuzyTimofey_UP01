using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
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
using up01.Models;

namespace up01
{
    /// <summary>
    /// Логика взаимодействия для AdminCatalogWindow.xaml
    /// </summary>
    public partial class AdminCatalogWindow : Window
    {
        User client = new User();
        User currentUser = new User();
        Zakaz zakaz = new Zakaz();

        // Список товаров для каталога
        List<Tovar> catalogTovars = new List<Tovar>();
        // Список размеров для выбранного товара
        List<Razmer> currentRazmers = new List<Razmer>();
        List<Subcategory> subcategories = new List<Subcategory>();

        public AdminCatalogWindow(User client, Zakaz zakaz, User currentUser)
        {
            InitializeComponent();

            this.client = client;
            this.currentUser = currentUser;
            this.zakaz = zakaz;

            string clientName = $"{client.Familia} {client.Imya}";
            InfoZakaz.Content = $"Заказ №{zakaz.Id}\nДата: {zakaz.DateAndTimeStart:dd.MM.yyyy HH:mm}\nКлиент: {clientName}";

            Sortirovka.Items.Add("Стандартный вид");
            Sortirovka.Items.Add("По возрастанию цены");
            Sortirovka.Items.Add("По убыванию цены");
            Sortirovka.SelectedIndex = 0;

            using (DBContext db = new DBContext())
            {
                subcategories = db.Subcategories.ToList();
            }

            Filter.Items.Add("Все категории");
            foreach (Subcategory subcategory in subcategories)
            {
                Filter.Items.Add(subcategory.Name);
            }
            Filter.SelectedIndex = 0;

            LoadSostav();
            LoadCatalog();
        }
        private void LoadSostav()
        {
            SostavZakaza_ListBox.Items.Clear();

            List<SostavZakaz> items;
            List<Razmer> razmers;
            List<Tovar> tovars;

            using (DBContext db = new DBContext())
            {
                items = db.SostavZakazs.Where(s => s.ZakazId == zakaz.Id).ToList();
                razmers = db.Razmers.ToList();
                tovars = db.Tovars.ToList();
            }

            foreach (var item in items)
            {
                var tovar = tovars.FirstOrDefault(t => t.Id == item.TovarId);
                var razmer = razmers.FirstOrDefault(r => r.Id == item.RazmerId);

                if (tovar != null)
                {
                    TextBlock tb = new TextBlock();
                    tb.TextWrapping = TextWrapping.Wrap;
                    tb.Margin = new Thickness(2);

                    tb.Text = $"{tovar.Name} (Размер {razmer.Name}) x {item.Kolichestvo}";
                    SostavZakaza_ListBox.Items.Add(tb);
                }
            }
        }

        private void LoadCatalog()
        {
            Tovari_ListBox.Items.Clear();
            catalogTovars.Clear();
            Razmer_ListBox.Items.Clear();
            currentRazmers.Clear();

            List<Proizvodstvo> proizvodstvos;

            using (DBContext db = new DBContext())
            {
                catalogTovars = db.Tovars.ToList();
                proizvodstvos = db.Proizvodstvos.ToList();
            }

            if (Filter.SelectedIndex != 0)
            {
                int selectedId = subcategories[Filter.SelectedIndex - 1].Id;
                catalogTovars = catalogTovars.Where(t => t.SubcategoryId == selectedId).ToList();
            }

            switch (Sortirovka.SelectedIndex)
            {
                case 1:
                    catalogTovars = catalogTovars.OrderBy(t => t.Stoimost).ToList();
                    break;
                case 2:
                    catalogTovars = catalogTovars.OrderByDescending(t => t.Stoimost).ToList();
                    break;
            }

            string poisk = PoiskBox.Text;

            if (poisk != "")
            {
                catalogTovars = catalogTovars.Where(t =>
                (
                    t.Name != null && t.Name.IndexOf(poisk, StringComparison.OrdinalIgnoreCase) >= 0
                )
                ||
                (
                    t.Opisanie != null && t.Opisanie.IndexOf(poisk, StringComparison.OrdinalIgnoreCase
                ) >= 0)).ToList();
            }

            foreach (Tovar tovar in catalogTovars)
            {
                var proizvodstvo = proizvodstvos.FirstOrDefault(p => p.Id == tovar.ProizvodstvoId);
                string prodName = proizvodstvo.Name;

                WrapPanel mainPanel = new WrapPanel();
                mainPanel.Margin = new Thickness(5);

                TextBlock inform = new TextBlock();
                inform.TextWrapping = TextWrapping.Wrap;
                inform.Width = 380;

                inform.Text = $"Товар: {tovar.Name}\nПроизводство: {prodName}\nЦена: {tovar.Stoimost:F2} руб.";

                mainPanel.Children.Add(inform);
                Tovari_ListBox.Items.Add(mainPanel);
            }
        }

        private void AddToZakaz_Click(object sender, RoutedEventArgs e)
        {
            if (Tovari_ListBox.SelectedIndex < 0 ||
                Tovari_ListBox.SelectedIndex >= catalogTovars.Count)
            {
                MessageBox.Show("Выберите товар из каталога.", "Добавление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Razmer_ListBox.SelectedIndex < 0 ||
                Razmer_ListBox.SelectedIndex >= currentRazmers.Count)
            {
                MessageBox.Show("Выберите размер товара.", "Добавление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(KolichestvoBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите количество целым числом больше нуля.", "Добавление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Tovar selectedTovar = catalogTovars[Tovari_ListBox.SelectedIndex];
            Razmer selectedRazmer = currentRazmers[Razmer_ListBox.SelectedIndex];

            try
            {
                using (DBContext db = new DBContext())
                using (var transaction = db.Database.BeginTransaction())
                {
                    Zakaz dbZakaz = db.Zakazs.FirstOrDefault(z => z.Id == zakaz.Id);

                    if (dbZakaz == null)
                    {
                        MessageBox.Show("Заказ не найден. Закройте окно и откройте его снова.", "Добавление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Проверяем остаток выбранного товара и размера
                    int prihod = db.PrihodTovars
                        .Where(pt => pt.TovarId == selectedTovar.Id && pt.RazmerId == selectedRazmer.Id)
                        .Sum(pt => (int?)pt.Kolichestvo) ?? 0;

                    int rashod = db.SostavZakazs
                        .Where(sz => sz.TovarId == selectedTovar.Id && sz.RazmerId == selectedRazmer.Id)
                        .Sum(sz => (int?)sz.Kolichestvo) ?? 0;

                    int ostatok = prihod - rashod;

                    if (qty > ostatok)
                    {
                        MessageBox.Show($"На складе недостаточно товара.\nДоступно: {Math.Max(0, ostatok)} шт.", "Добавление товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    SostavZakaz existingItem = db.SostavZakazs.FirstOrDefault(s =>
                        s.ZakazId == dbZakaz.Id &&
                        s.TovarId == selectedTovar.Id &&
                        s.RazmerId == selectedRazmer.Id);

                    if (existingItem != null)
                    {
                        existingItem.Kolichestvo += qty;
                    }
                    else
                    {
                        SostavZakaz newSostav = new SostavZakaz();
                        newSostav.ZakazId = dbZakaz.Id;
                        newSostav.TovarId = selectedTovar.Id;
                        newSostav.RazmerId = selectedRazmer.Id;
                        newSostav.Kolichestvo = qty;

                        db.SostavZakazs.Add(newSostav);
                    }

                    // Сначала сохраняем состав, чтобы затем пересчитать сумму
                    db.SaveChanges();

                    decimal summa = (
                        from sostav in db.SostavZakazs
                        join tovar in db.Tovars on sostav.TovarId equals tovar.Id
                        where sostav.ZakazId == dbZakaz.Id
                        select (decimal?)(tovar.Stoimost * sostav.Kolichestvo)
                    ).Sum() ?? 0;

                    dbZakaz.Sum = summa;

                    db.SaveChanges();
                    transaction.Commit();
                }

                // Обновляем состав после успешного сохранения
                LoadSostav();
                KolichestvoBox.Text = "1";

                MessageBox.Show("Товар добавлен в заказ.", "Добавление товара",MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось добавить товар в заказ.\n\n{ex.GetBaseException().Message}","Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Tovari_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Razmer_ListBox.Items.Clear();
            currentRazmers.Clear();

            if (Tovari_ListBox.SelectedIndex < 0 ||
                Tovari_ListBox.SelectedIndex >= catalogTovars.Count)
            {
                return;
            }

            Tovar selectedTovar = catalogTovars[Tovari_ListBox.SelectedIndex];

            using (DBContext db = new DBContext())
            {
                // Загружаем размеры вместе с записями прихода товара
                List<PrihodTovar> prihodTovars = db.PrihodTovars
                    .Include(pt => pt.Razmer)
                    .Where(pt => pt.TovarId == selectedTovar.Id)
                    .ToList();

                currentRazmers = prihodTovars
                    .Where(pt => pt.Razmer != null)
                    .Select(pt => pt.Razmer)
                    .DistinctBy(razmer => razmer.Id)
                    .ToList();
            }

            foreach (Razmer razmer in currentRazmers)
            {
                Razmer_ListBox.Items.Add(razmer.Name.Trim());
            }

            if (Razmer_ListBox.Items.Count > 0)
            {
                Razmer_ListBox.SelectedIndex = 0;
            }
        }

        private void EditSpisok_btn_Click(object sender, RoutedEventArgs e)
        {
            LoadCatalog();
        }
    }
}
