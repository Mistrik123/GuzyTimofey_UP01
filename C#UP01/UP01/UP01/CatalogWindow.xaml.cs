using up01.Models;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        User? currentUser;

        List<Tovar> tovars = new List<Tovar>();
        List<Subcategory> subcategories = new List<Subcategory>();

        public CatalogWindow(User? currentUser)
        {
            InitializeComponent();

            this.currentUser = currentUser;

            if (currentUser == null)
            {
                FIO.Content = "Гость";
                SearchPanel.Visibility = Visibility.Collapsed;
                Korzina_btn.Visibility = Visibility.Collapsed;
            }
            else
            {
                FIO.Content = currentUser.Familia + " " + currentUser.Imya + " " + currentUser.Otchestvo;
            }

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
                Filter.Items.Add(subcategory.Name);
            Filter.SelectedIndex = 0;


            LoadCatalog();
        }

        private void LoadCatalog()
        {
            ListBox_Tovar.Items.Clear();

            List<Proizvodstvo> proizvodstvos;
            List<Subcategory> subcat;

            using (DBContext db = new DBContext())
            {
                tovars = db.Tovars.ToList();
                proizvodstvos = db.Proizvodstvos.ToList();
                subcat = db.Subcategories.ToList();
            }

            if (Filter.SelectedIndex != 0)
            {
                int selectedId = subcategories[Filter.SelectedIndex - 1].Id;

                tovars = tovars.Where(t => t.SubcategoryId == selectedId).ToList();
            }

            switch (Sortirovka.SelectedIndex)
            {
                case 1:
                    tovars = tovars.OrderBy(t => t.Stoimost).ToList();
                    break;
                case 2:
                    tovars = tovars.OrderByDescending(t => t.Stoimost).ToList();
                    break;

            }

            string poisk = PoiskBox.Text;

            if (poisk != "")
            {
                tovars = tovars.Where(t => (t.Name != null &&
                    t.Name.IndexOf(poisk, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (t.Opisanie != null && t.Opisanie.IndexOf(poisk,
                    StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            }

            foreach (Tovar tovar in tovars)
            {
                WrapPanel mainPanel = new WrapPanel();

                string basePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Images", "Tovari");

                // если в БД пусто то будет заглушка
                string fullPath = "";
                if (tovar.Image == null)
                {//Путь к заглушке в папке Tovari
                    fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(basePath, "picture.png"));
                }
                else
                {
                    fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(basePath, tovar.Image));
                }

                Image img = new Image();
                img.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                img.Width = 200;
                img.Margin = new Thickness(10);

                StackPanel infoPanel = new StackPanel();
                infoPanel.Width = 300;

                string proizvodstvo = proizvodstvos.FirstOrDefault(f => f.Id == tovar.ProizvodstvoId).Name;
                TextBlock name = new TextBlock();
                name.Text = proizvodstvo + " | " + tovar.Name;
                name.HorizontalAlignment = HorizontalAlignment.Center;
                name.Margin = new Thickness(0, 0, 0, 10);
                name.TextWrapping = TextWrapping.Wrap;

                string subcategory = subcat.FirstOrDefault(f => f.Id == tovar.SubcategoryId).Name;
                TextBlock category = new TextBlock();
                category.Text = subcategory;

                int ostatok = GetOstatok(tovar);

                TextBlock ostatokText = new TextBlock();

                if (ostatok > 5) ostatokText.Text = "Много";

                else ostatokText.Text = "Мало";


                if (ostatok <= 3) mainPanel.Background = Brushes.LightCoral;


                TextBlock sostav = new TextBlock();
                sostav.Text = tovar.Sostav;
                sostav.TextWrapping = TextWrapping.Wrap;

                infoPanel.Children.Add(name);
                infoPanel.Children.Add(category);
                infoPanel.Children.Add(ostatokText);
                infoPanel.Children.Add(sostav);

                Label stoimost = new Label();
                stoimost.Content = GetStoimost(tovar).ToString("F2") + " руб.";
                stoimost.FontSize = 20;
                stoimost.Margin = new Thickness(10, 0, 0, 0);
                stoimost.VerticalAlignment = VerticalAlignment.Center;

                mainPanel.Children.Add(img);
                mainPanel.Children.Add(infoPanel);
                mainPanel.Children.Add(stoimost);

                ListBox_Tovar.Items.Add(mainPanel);
            }

        }

        private decimal GetStoimost(Tovar tovar)
        {
            List<SostavZakaz> allZakaziSTovarom = new List<SostavZakaz>();
            List<SostavZakaz> zakaziOld = new List<SostavZakaz>();
            List<Zakaz> allZakazi = new List<Zakaz>();

            using (DBContext db = new DBContext())
            {
                allZakaziSTovarom = db.SostavZakazs.Where(w => w.TovarId == tovar.Id).ToList();
                allZakazi = db.Zakazs.ToList();
            }

            if (allZakaziSTovarom != null)
            {
                foreach (SostavZakaz zakazSostav in allZakaziSTovarom)
                {
                    Zakaz zakaz = allZakazi.FirstOrDefault(f => f.Id == zakazSostav.ZakazId);

                    DateTime proshliyMonth = DateTime.Now.AddMonths(-1);

                    if (zakaz != null && zakaz.StatusId != 1 && zakaz.DateAndTimeStart.Month == proshliyMonth.Month
                        && zakaz.DateAndTimeStart.Year == proshliyMonth.Year) zakaziOld.Add(zakazSostav);
                }

                if (zakaziOld.Count > 0)
                {
                    return tovar.Stoimost;
                }
                else
                {
                    return tovar.Stoimost - (tovar.Stoimost * Convert.ToDecimal(0.25));
                }
            }
            else
                return tovar.Stoimost;
        }

        private int GetOstatok(Tovar tovar)
        {
            using (DBContext db = new DBContext())
            {
                int prihod = db.PrihodTovars
                    .Where(p => p.TovarId == tovar.Id)
                    .Sum(p => (int?)p.Kolichestvo) ?? 0;

                int rashod = db.SostavZakazs
                    .Where(s => s.TovarId == tovar.Id)
                    .Sum(s => (int?)s.Kolichestvo) ?? 0;

                return prihod - rashod;
            }
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            Close();
        }

        private void EditSpisok_btn_Click(object sender, RoutedEventArgs e)
        {
            LoadCatalog();
        }

        private void ListBox_Tovar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (ListBox_Tovar.SelectedIndex < 0 || ListBox_Tovar.SelectedIndex >= tovars.Count) return;

            Tovar currentTovar = tovars[ListBox_Tovar.SelectedIndex];

            TovarWindow tw = new TovarWindow(currentTovar, currentUser);
            tw.ShowDialog();
            LoadCatalog();
        }

        private void Korzina_btn_Click(object sender, RoutedEventArgs e)
        {
            KorzinaWindow kw = new KorzinaWindow(currentUser);
            kw.Show();
            Close();
        }
    }
}
