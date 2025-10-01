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
    /// Логика взаимодействия для YchetPages.xaml
    /// </summary>
    public partial class YchetPages : Page
    {
        private List<AppData.Ychet> ychetList = new List<AppData.Ychet>
        {
            new AppData.Ychet { IDYchet = 1, IDPIR = 1, Date = new DateTime(2024, 1, 1), Status = "На учете" },
            new AppData.Ychet { IDYchet = 2, IDPIR = 2, Date = new DateTime(2024, 1, 15), Status = "Снят с учета" },
            new AppData.Ychet { IDYchet = 3, IDPIR = 3, Date = new DateTime(2024, 2, 1), Status = "На учете" },
            new AppData.Ychet { IDYchet = 4, IDPIR = 4, Date = new DateTime(2024, 2, 15), Status = "На учете" },
            new AppData.Ychet { IDYchet = 5, IDPIR = 5, Date = new DateTime(2024, 3, 1), Status = "Снят с учета" }
        };

        public YchetPages()
        {
            InitializeComponent();
            YchetDataGrid.ItemsSource = ychetList;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
        private void Delete(object sender, RoutedEventArgs e)
        {
            var selectedYchet = YchetDataGrid.SelectedItem as AppData.Ychet;
            if (selectedYchet != null)
            {
                ychetList.Remove(selectedYchet);
                YchetDataGrid.ItemsSource = null;
                YchetDataGrid.ItemsSource = ychetList;
            }
        }
        private void Add(object sender, RoutedEventArgs e)
        {
            var newYchet = new AppData.Ychet
            {
                IDYchet = ychetList.Count + 1,
                IDPIR = 1,
                Date = DateTime.Now,
                Status = "На учете"
            };
            ychetList.Add(newYchet);
            YchetDataGrid.ItemsSource = null;
            YchetDataGrid.ItemsSource = ychetList;
        }
        private void Edit(object sender, RoutedEventArgs e)
        {
            var selectedYchet = YchetDataGrid.SelectedItem as AppData.Ychet;
            if (selectedYchet != null)
            {
                // Здесь можно добавить логику редактирования
                YchetDataGrid.ItemsSource = null;
                YchetDataGrid.ItemsSource = ychetList;
            }
        }
        private void Filtr(object sender, RoutedEventArgs e)
        {
            // Здесь можно добавить логику фильтрации
        }
    }
}
