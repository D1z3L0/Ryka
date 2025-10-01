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
    /// Логика взаимодействия для WorkPirsonPages.xaml
    /// </summary>
    public partial class WorkPirsonPages : Page
    {
        private List<AppData.ZekiRabota> workList = new List<AppData.ZekiRabota>
        {
            new AppData.ZekiRabota { ID = 1, IDPIR = 1, IDWork = 1, DateStart = new DateTime(2024, 1, 1), DateEnd = new DateTime(2024, 12, 31) },
            new AppData.ZekiRabota { ID = 2, IDPIR = 2, IDWork = 2, DateStart = new DateTime(2024, 1, 15), DateEnd = new DateTime(2024, 12, 31) },
            new AppData.ZekiRabota { ID = 3, IDPIR = 3, IDWork = 3, DateStart = new DateTime(2024, 2, 1), DateEnd = new DateTime(2024, 12, 31) },
            new AppData.ZekiRabota { ID = 4, IDPIR = 4, IDWork = 4, DateStart = new DateTime(2024, 2, 15), DateEnd = new DateTime(2024, 12, 31) },
            new AppData.ZekiRabota { ID = 5, IDPIR = 5, IDWork = 5, DateStart = new DateTime(2024, 3, 1), DateEnd = new DateTime(2024, 12, 31) }
        };

        public WorkPirsonPages()
        {
            InitializeComponent();
            WorkPirsonDataGrid.ItemsSource = workList;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
        private void Delete(object sender, RoutedEventArgs e)
        {
            var selectedWork = WorkPirsonDataGrid.SelectedItem as AppData.ZekiRabota;
            if (selectedWork != null)
            {
                workList.Remove(selectedWork);
                WorkPirsonDataGrid.ItemsSource = null;
                WorkPirsonDataGrid.ItemsSource = workList;
            }
        }
        private void Add(object sender, RoutedEventArgs e)
        {
            var newWork = new AppData.ZekiRabota
            {
                ID = workList.Count + 1,
                IDPIR = 1,
                IDWork = 1,
                DateStart = DateTime.Now,
                DateEnd = DateTime.Now.AddYears(1)
            };
            workList.Add(newWork);
            WorkPirsonDataGrid.ItemsSource = null;
            WorkPirsonDataGrid.ItemsSource = workList;
        }
        private void Edit(object sender, RoutedEventArgs e)
        {
            var selectedWork = WorkPirsonDataGrid.SelectedItem as AppData.ZekiRabota;
            if (selectedWork != null)
            {
                // Здесь можно добавить логику редактирования
                WorkPirsonDataGrid.ItemsSource = null;
                WorkPirsonDataGrid.ItemsSource = workList;
            }
        }
        private void Filtr(object sender, RoutedEventArgs e)
        {
            // Здесь можно добавить логику фильтрации
        }
    }
}
