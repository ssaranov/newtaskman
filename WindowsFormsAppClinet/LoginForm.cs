using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppClinet
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Program.Connection.Close();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;

            string response = Program.Connection.Send($"LOGIN|{login}|{password}");

            switch (response)
            {
                case "NOT_FOUND":
                    MessageBox.Show("Не найден пользователь с таким логином");
                    break;
                case "WRONG_PASSWORD":
                    MessageBox.Show("Найден пользователь, но не верный пароль");
                    break;
                case "SUCCESS":
                    MessageBox.Show("Вход успешен");
                    break;
            }
        }
    }
}
