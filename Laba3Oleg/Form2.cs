using System;
using System.Linq;
using System.Windows.Forms;

namespace Laba3Oleg
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        string password;
        int conditions;
        string error;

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
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            password = textBox1.Text;
            conditions = 0;
            error = ""; // сброс сообщения об ошибке

            if (string.IsNullOrEmpty(password))
            {
                textBox2.Text = "Введите пароль!";
                return;
            }

            CheckPasswordLength();
            CheckPasswordDigits();
            ShowPasswordStrength();
        }

        public void CheckPasswordLength()
        {
            if (password.Length < 8 || password.Length > 19)
            {
                error  = "Пароль должен содержать 8-19 символов!";
                return;
            }

            if (password.Length >= 8 && password.Length <= 19)
            {
                conditions++;
            }

            if (password.Length >= 12 && password.Length <= 19)
            {
                conditions++;
            }

            if (password.Length >= 16 && password.Length <= 19)
            {
                conditions++;
            }
        }

        public void ShowPasswordStrength()
        {
            if (!string.IsNullOrEmpty(error))
            {
                textBox2.Text = error;
                return;
            }
            else if (conditions == 1)
            {
                textBox2.Text = "Слабый пароль!";
            }
            else if (conditions == 2)
            {
                textBox2.Text = "Средний пароль!";
            }
            else if (conditions == 3)
            {
                textBox2.Text = "Надёжный пароль!";
            }
        }

        public void CheckPasswordDigits()
        {
            if (password.Length >= 8 && password.Length <= 19)
            {
                if (password.Any(char.IsDigit)) // .Any() - метод Linq, который проверяет, удовлетворяет ли хотя бы один элемент коллекции условию; char.IsDigit - встроенный метод C#, который проверяет, является ли символ цифрой (0-9)
                {
                    return;
                }
                else
                {
                    error = "Пароль должен содержать хотя бы одну цифру!";
                }
            }
        }
    }
}
