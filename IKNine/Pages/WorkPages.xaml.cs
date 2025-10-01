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
using IKNine.Pages;

namespace IKNine.Pages
{
    /// <summary>
    /// Логика взаимодействия для WorkPages.xaml
    /// </summary>
    public partial class WorkPages : Page
    {
        private List<AppData.Rabota> workList = new List<AppData.Rabota>
        {
            new AppData.Rabota { IDWORK = 1, prof = "Слесарь", needskill = "Работа с инструментом", workkooficent = 2, money = 30000 },
            new AppData.Rabota { IDWORK = 2, prof = "Повар", needskill = "Готовка, санитария", workkooficent = 1, money = 25000 },
            new AppData.Rabota { IDWORK = 3, prof = "Строитель", needskill = "Кирпичная кладка", workkooficent = 3, money = 35000 },
            new AppData.Rabota { IDWORK = 4, prof = "Уборщик", needskill = "Уборка помещений", workkooficent = 1, money = 20000 },
            new AppData.Rabota { IDWORK = 5, prof = "Электрик", needskill = "Работа с электрикой", workkooficent = 2, money = 32000 }
        };

        public WorkPages()
        {
            InitializeComponent();
            WorkDataGrid.ItemsSource = workList;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            var selectedWork = WorkDataGrid.SelectedItem as AppData.Rabota;
            if (selectedWork != null)
            {
                workList.Remove(selectedWork);
                WorkDataGrid.ItemsSource = null;
                WorkDataGrid.ItemsSource = workList;
            }
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            var newWork = new AppData.Rabota
            {
                IDWORK = workList.Count + 1,
                prof = "Новая работа",
                needskill = "Новые навыки",
                workkooficent = 1,
                money = 25000
            };
            workList.Add(newWork);
            WorkDataGrid.ItemsSource = null;
            WorkDataGrid.ItemsSource = workList;
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            var selectedWork = WorkDataGrid.SelectedItem as AppData.Rabota;
            if (selectedWork != null)
            {
                // Здесь можно добавить логику редактирования
                WorkDataGrid.ItemsSource = null;
                WorkDataGrid.ItemsSource = workList;
            }
        }

        private void Filtr(object sender, RoutedEventArgs e)
        {
            // Здесь можно добавить логику фильтрации
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {

        }
    }
}
