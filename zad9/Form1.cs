namespace zad9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Из Цельсия в Фаренгейты
        private double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        // Из Фаренгейтов в Цельсий
        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        private void btnConvertToF_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtInput.Text, out double celsius))
            {
                double result = CelsiusToFahrenheit(celsius);
                lblResult.Text = $"Результат: {result:F2} °F";
            }
            else
            {
                MessageBox.Show("Введите корректное число!");
            }
        }

        private void btnConvertToC_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtInput.Text, out double fahrenheit))
            {
                double result = FahrenheitToCelsius(fahrenheit);
                lblResult.Text = $"Результат: {result:F2} °C";
            }
            else
            {
                MessageBox.Show("Введите корректное число!");
            }
        }
    }
}
