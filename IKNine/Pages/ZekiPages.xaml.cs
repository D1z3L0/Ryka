using IKNine.AppData;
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

namespace IKNine.Pages
{
    /// <summary>
    /// Логика взаимодействия для ZekiPages.xaml
    /// </summary>
    public partial class ZekiPages : Page
    {
        private List<AppData.Zeki> zekiList = new List<AppData.Zeki>
        {
            new AppData.Zeki { IDPIR = 1, FIO = "Иванов Иван Иванович", Gender = "М", Birhday = new DateTime(1990, 1, 1), Heatlh = "Хорошее" },
            new AppData.Zeki { IDPIR = 2, FIO = "Петров Петр Петрович", Gender = "М", Birhday = new DateTime(1985, 5, 15), Heatlh = "Среднее" },
            new AppData.Zeki { IDPIR = 3, FIO = "Сидорова Анна Петровна", Gender = "Ж", Birhday = new DateTime(1988, 8, 20), Heatlh = "Хорошее" },
            new AppData.Zeki { IDPIR = 4, FIO = "Козлов Алексей Николаевич", Gender = "М", Birhday = new DateTime(1992, 3, 10), Heatlh = "Плохое" },
            new AppData.Zeki { IDPIR = 5, FIO = "Морозова Елена Сергеевна", Gender = "Ж", Birhday = new DateTime(1987, 11, 25), Heatlh = "Среднее" }
        };

        public ZekiPages()
        {
            InitializeComponent();
            ZekiDataGrid.ItemsSource = zekiList;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            var selectedZeki = ZekiDataGrid.SelectedItem as AppData.Zeki;
            if (selectedZeki != null)
            {
                zekiList.Remove(selectedZeki);
                ZekiDataGrid.ItemsSource = null;
                ZekiDataGrid.ItemsSource = zekiList;
            }
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            var newZeki = new AppData.Zeki
            {
                IDPIR = zekiList.Count + 1,
                FIO = "Новый заключенный",
                Gender = "М",
                Birhday = DateTime.Now,
                Heatlh = "Среднее"
            };
            zekiList.Add(newZeki);
            ZekiDataGrid.ItemsSource = null;
            ZekiDataGrid.ItemsSource = zekiList;
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            var selectedZeki = ZekiDataGrid.SelectedItem as AppData.Zeki;
            if (selectedZeki != null)
            {
                // Здесь можно добавить логику редактирования
                ZekiDataGrid.ItemsSource = null;
                ZekiDataGrid.ItemsSource = zekiList;
            }
        }

        private void Filtr(object sender, RoutedEventArgs e)
        {
            // Здесь можно добавить логику фильтрации
        }
    }
}
