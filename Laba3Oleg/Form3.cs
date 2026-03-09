using System;
using System.Windows.Forms;

namespace Laba3Oleg
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        double temperature;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            conversion(temperature);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        public void conversion(double temperature)
        {
            // Конвертация из Цельсия в Фаренгейты:
            if (!string.IsNullOrEmpty(textBox1.Text) && double.TryParse(textBox1.Text, out temperature))
            {
                double tF = (temperature * 9 / 5) + 32;
                textBox2.Text = tF.ToString("F1");
            }
            // Конвертация из Фаренгейтов в Цельсии:
            else if (!string.IsNullOrEmpty(textBox2.Text) && double.TryParse(textBox2.Text, out temperature))
            {
                double tC = (temperature - 32) * 5 / 9;
                textBox1.Text = tC.ToString("F1");
            }
        }
    }
}
