using AP3_AppliC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public partial class FormConnexion : Form
    {
        private bool _masquerMotDePasse = true;
        public FormConnexion()
        {
            InitializeComponent();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string mdp = tbMdp.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(mdp))
            {
                MessageBox.Show("Veuillez remplir tous les champs !");
                return;
            }

            using (var context = new Ap3JjjContext())
            {
                var admin = context.Admins.FirstOrDefault(a => a.Login == login);

                if (admin != null && BCrypt.Net.BCrypt.Verify(mdp, admin.Mdp))
                {
                    // ✅ Connexion réussie - Demander l'OTP
                    FormOtp formOtp = new FormOtp(admin.IdAdmin, admin.Email, admin.Login);

                    if (formOtp.ShowDialog() == DialogResult.OK)
                    {
                        // OTP validé - Connexion complète
                        MessageBox.Show("Connexion réussie !");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Vérification OTP échouée.");
                    }
                }
                else
                {
                    MessageBox.Show("Login ou mot de passe incorrect !");
                }
            }
        }

        private void btnInscription_Click(object sender, EventArgs e)
        {
            FormConnexion formConnexion = Application.OpenForms["FormConnexion"] as FormConnexion;

            if (formConnexion != null)
            {
                formConnexion.Enabled = false; // Désactive le formulaire
            }

            FormInscription formInscription = new FormInscription();

            // Quand on ferme FormInscription, réactiver FormConnexion
            formInscription.FormClosed += (s, args) =>
            {
                if (formConnexion != null)
                    formConnexion.Enabled = true; // Réactive le formulaire
            };

            formInscription.Show();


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

        private void FormConnexion_Load(object sender, EventArgs e)
        {
            tbMdp.PasswordChar = '*';
            tbMdp.UseSystemPasswordChar = false;
        }
    }
}
