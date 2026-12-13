using AP3_AppliC.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public partial class FormInscription : Form
    {
        private bool _masquerMotDePasse = true;
        public FormInscription()
        {

            InitializeComponent();
           
        }

        private void btnInscription_Click(object sender, EventArgs e)
        {

            string email = tbMail.Text.Trim();
            string login = tbLogin.Text.Trim();
            string mdp = tbMdp.Text.Trim();


            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(mdp))
            {
                MessageBox.Show("Veuillez remplir tous les champs !");
                return;
            }

            if (!IsStrongPassword(mdp))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 8 caractères, une majuscule, une minuscule, un chiffre et un caractère spécial.");
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Veuillez entrer un email valide !");
                return;
            }


            using (var context = new Ap3JjjContext())
            {


                var nouvelAdmin = new Admin
                {
                    Login = login,
                    Mdp = BCrypt.Net.BCrypt.HashPassword(mdp),
                    Email = email
                };

                context.Admins.Add(nouvelAdmin);
                context.SaveChanges();

                MessageBox.Show("Inscription réussie !");
                tbLogin.Clear();
                tbMdp.Clear();
                tbMail.Clear();
            }
            this.Close();
        }

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsStrongPassword(string password)
        {
            // Vérifie la longueur minimale
            if (password.Length < 8)
                return false;

            // Vérifie la présence d'une majuscule
            if (!Regex.IsMatch(password, "[A-Z]"))
                return false;

            // Vérifie la présence d'une minuscule
            if (!Regex.IsMatch(password, "[a-z]"))
                return false;

            // Vérifie la présence d'un chiffre
            if (!Regex.IsMatch(password, "[0-9]"))
                return false;

            // Vérifie la présence d'un caractère spécial
            if (!Regex.IsMatch(password, "[^a-zA-Z0-9]"))
                return false;

            // Si toutes les conditions sont remplies
            return true;
        }

        private void FormInscription_Load(object sender, EventArgs e)
        {
            tbMdp.PasswordChar = '*';
            tbMdp.UseSystemPasswordChar = false;
            
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (_masquerMotDePasse)
            {
                // Affiche le mot de passe
                tbMdp.PasswordChar = '\0'; // Caractère nul = affiche le texte en clair
                btnTogglePassword.Text = "Masquer"; // Change le texte du bouton
            }
            else
            {
                // Masque le mot de passe
                tbMdp.PasswordChar = '*';
                btnTogglePassword.Text = "Afficher"; // Change le texte du bouton
            }
            _masquerMotDePasse = !_masquerMotDePasse;
        }
    }
}
