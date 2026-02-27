using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (registerButton.Visible)
            {
                registerButton.Hide();
                passwordFeild.Show();
                usernameFeild.Show();

                ShowOrHideLable(passwordFeild, label2);
                ShowOrHideLable(usernameFeild, label1);
            }
            else if (!loginButton.Visible)
            {
                registerButton.Hide();
                passwordFeild.Hide();
                usernameFeild.Hide();
                MessageBox.Show(usernameFeild.Text + " welcome to dissUP");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (loginButton.Visible)
            {
                loginButton.Hide();
                passwordFeild.Show();
                usernameFeild.Show();
                ShowOrHideLable(passwordFeild, label2);
                ShowOrHideLable(usernameFeild, label1);
            }
            else if(!loginButton.Visible)
            {
                if (usernameFeild.Text != "" && passwordFeild.Text != "")
                {
                    registerButton.Hide();
                    passwordFeild.Hide();
                    usernameFeild.Hide();
                    MessageBox.Show(usernameFeild.Text + " welcome to dissUP");
                }
                else MessageBox.Show("You forgot something");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            ShowOrHideLable(usernameFeild, label1);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ShowOrHideLable(passwordFeild, label2);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            passwordFeild.Hide();
            usernameFeild.Hide();
            label1.Hide();
            label2.Hide();
        }
         
        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void ShowOrHideLable(TextBox textBox, Label label)
        {
            if (textBox.Text == "")
            {
                label.Show();
            }
            else label.Hide();
        }
    }
}
