using System;
using System.Windows.Forms;

namespace Laba3Oleg
{
    public partial class Form1 : Form
    {

        double numbers;
        double sale;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out numbers))
            {
                numbers = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            calculateSale(numbers);
            textBox2.Text = sale.ToString("F2"); // F2 - до 2 знаков после запятой
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        public void calculateSale(double numbers)
        {
            if (numbers < 0)
            {
                MessageBox.Show("Стоимость товара не может быть отрицательной!",
                              "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                sale = 0;
                return;
            }
            if (numbers >= 5000)
            {
                sale = numbers * 0.9;
            }
            else if (numbers >= 1000)
            {
                sale = numbers * 0.95;
            }
            else
            {
                sale = numbers;
            }
        }
    }
}
