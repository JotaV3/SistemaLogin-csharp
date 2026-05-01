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
    public partial class LoginForm : Form
    {
        public EventHandler OnUserCancelLogin;
        public EventHandler OnUserLogged;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void CleanFields()
        {
            txtBoxUsername.Text = string.Empty;
            txtBoxPassword.Text = string.Empty;
        }

        #region Eventos dos botões
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtBoxUsername.Text;
            string password = txtBoxPassword.Text;

            if(UserRegister.VerifyRegister(username, password))
            {
                Close();
                OnUserLogged?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                CleanFields();
                txtBoxUsername.Focus();

                MessageBox.Show("Usuário ou senha incorretos. Tente novamente.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            OnUserCancelLogin?.Invoke(this, EventArgs.Empty);
        }
        #endregion      
    }
}
