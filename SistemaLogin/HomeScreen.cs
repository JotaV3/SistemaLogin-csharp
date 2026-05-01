using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaLogin
{
    public partial class HomeScreen : Form
    {
        public HomeScreen()
        {
            InitializeComponent();
        }

        private void CreateLoginForm()
        {
            LoginForm loginForm = new LoginForm();

            loginForm.OnUserCancelLogin += (s, a) =>
            {
                Application.Exit();
            };

            loginForm.OnUserLogged += (s, a) =>
            {
                label.Text = $"Bem-vindo, {UserRegister.UserLoged.Username}!";
            };

            loginForm.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (UserRegister.UserLoged == null)
            {
                CreateLoginForm();
            }
        }
    }
}
