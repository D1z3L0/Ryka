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
    /// Логика взаимодействия для YKRFPages.xaml
    /// </summary>
    public partial class YKRFPages : Page
    {
        private List<YKRF> ykrfList = new List<YKRF>
        {
            new YKRF { IDYK = 1, Stat = "Статья 1", textstat = "Кража", Heavy = "Средняя", srok = 5, udo = true, workda = true },
            new YKRF { IDYK = 2, Stat = "Статья 2", textstat = "Грабеж", Heavy = "Тяжелая", srok = 7, udo = true, workda = true },
            new YKRF { IDYK = 3, Stat = "Статья 3", textstat = "Мошенничество", Heavy = "Легкая", srok = 3, udo = false, workda = true },
            new YKRF { IDYK = 4, Stat = "Статья 4", textstat = "Вымогательство", Heavy = "Тяжелая", srok = 8, udo = true, workda = true },
            new YKRF { IDYK = 5, Stat = "Статья 5", textstat = "Хулиганство", Heavy = "Средняя", srok = 4, udo = false, workda = true }
        };

        public YKRFPages()
        {
            InitializeComponent();
            YkrfDataGrid.ItemsSource = ykrfList;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
        private void Delete(object sender, RoutedEventArgs e)
        {
            var selectedYkrf = YkrfDataGrid.SelectedItem as YKRF;
            if (selectedYkrf != null)
            {
                ykrfList.Remove(selectedYkrf);
                YkrfDataGrid.ItemsSource = null;
                YkrfDataGrid.ItemsSource = ykrfList;
            }
        }
        private void Add(object sender, RoutedEventArgs e)
        {
            var newYkrf = new YKRF
            {
                IDYK = ykrfList.Count + 1,
                Stat = "Новая статья",
                textstat = "Новое преступление",
                Heavy = "Средняя",
                srok = 5,
                udo = true,
                workda = true
            };
            ykrfList.Add(newYkrf);
            YkrfDataGrid.ItemsSource = null;
            YkrfDataGrid.ItemsSource = ykrfList;
        }
        private void Filtr(object sender, RoutedEventArgs e)
        {
            var newYkrf = new YKRF
            {
                IDYK = ykrfList.Count + 1,
                Stat = "Новая статья",
                textstat = "Новое преступление",
                Heavy = "Средняя",
                srok = 5,
                udo = true,
                workda = true
            };
            ykrfList.Add(newYkrf);
            YkrfDataGrid.ItemsSource = null;
            YkrfDataGrid.ItemsSource = ykrfList;
        }
    }
    }
}
