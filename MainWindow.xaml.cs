using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace Walidacja
{
    public partial class MainWindow : Window
    {
        Pacjent p;
        public MainWindow()
        {
            InitializeComponent();
            p = new Pacjent();
            this.DataContext = p;
        }
    }
}
