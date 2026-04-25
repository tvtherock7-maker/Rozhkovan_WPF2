using System.Windows;
using Rozhkovan.Calculatorbib;

namespace Rozhkovan_WPF
{
    public partial class MainWindow : Window
    {
        private Calculator _calculator = new Calculator();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            txtDisplay.Text += button.Content.ToString();
        }

        private void Btn_Clear(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "";
        }

        private void Btn_Equals(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = _calculator.Calculate(txtDisplay.Text);
                txtDisplay.Text = result.ToString();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка вычисления: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}