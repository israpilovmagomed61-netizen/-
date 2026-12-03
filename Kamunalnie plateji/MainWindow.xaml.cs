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
using System.Xml.XPath;

namespace Kamunalnie_plateji
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double x = double.Parse(txtBatt.Text);
                double y = double.Parse(txtKub.Text);
                double z = double.Parse(txtMvkube.Text);

                double B = double.Parse(txtX.Text);
                double G = double.Parse(txtY.Text);
                double M = double.Parse(txtZ.Text);

                if (B <= 0 || G <= 0 || M <= 0 || x < 0 || y < 0 || z < 0)
                {
                    MessageBox.Show("Проверьте введеные данные!");
                    return;
                }
                double S = B * x + G * y + M * z;
                string result = $"Сумма комунальных платежей: {S:F2} руб.\n";

                if (B * x + G * y + M * z > 5000)
                {
                    result += "Превышен лимит";
                }
                else
                {
                    if (z == 0)
                    {
                        MessageBox.Show("Невозможно вычислить K: z равно нулю!");
                        return;
                    }
                    double K = (x * y) / z;
                    result += $"Коэффициент K = " +K;
                }
                txtResult.Text = result;
            }
            catch (FormatException)
            {



                MessageBox.Show(
        "Введите корректные числовые значения!");
            }

        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {      
           txtBatt.Clear();
            txtKub.Clear();
            txtMvkube.Clear();
            txtX.Clear();
            txtY.Clear();
            txtZ.Clear();
            txtResult.Clear();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtBatt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}