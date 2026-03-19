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

namespace WpfApp3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int currentFloor = 1;
        double floor1 = 200;
        double floor2 = 120;
        double floor3 = 40;
        bool doorsOpen = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        void MoveTo(double position, int floor)
        {
            if (doorsOpen == true)
            {
                MessageBox.Show("Закройте дверь литфа!");
            }
            else
            {
            Canvas.SetTop(LiftCabin, position);
            currentFloor = floor;
            StatusText.Text = $"На этаже {floor}, двери открыты";
            doorsOpen = true;
            }
            
        }

        private void GoToFloor1_Click(object sender, RoutedEventArgs e)
        {
                MoveTo(floor1, 1);
        }

        private void GoToFloor2_Click(object sender, RoutedEventArgs e)
        {
            MoveTo(floor2, 2);
        }

        private void GoToFloor3_Click(object sender, RoutedEventArgs e)
        {
            MoveTo(floor3, 3);
        }
        private void OpenDoor_Click(object sender, RoutedEventArgs e)
        {
            doorsOpen = true;
            StatusText.Text = $"Этаж {currentFloor}, двери открыты";
        }
        private void CloseDoor_Click(object sender, RoutedEventArgs e)
        {
            doorsOpen = false;
            StatusText.Text = $"Этаж {currentFloor}, двери закрыты";
        }
    }
}
