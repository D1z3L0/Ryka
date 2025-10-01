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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void NavigateToWorkPages(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new WorkPages());
        }

        private void NavigateToWorkPirsonPages(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new WorkPirsonPages());
        }

        private void NavigateToYKRFPages(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new YKRFPages());
        }

        private void NavigateToZekiPages(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ZekiPages());
        }

        private void NavigateToYchetPages(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new YchetPages());
        }
    }
}
