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
    public partial class FormOtp : Form
    {
        private int idAdmin;
        private string emailAdmin;
        private string nomAdmin;

        public FormOtp(int idAdmin, string emailAdmin, string nomAdmin)
        {
            InitializeComponent();
            this.idAdmin = idAdmin;
            this.emailAdmin = emailAdmin;
            this.nomAdmin = nomAdmin;
        }

        private void FormOtp_Load(object sender, EventArgs e)
        {
            // Générer et envoyer l'OTP
            string codeOtp = OtpService.CreerOtp(idAdmin);

            if (codeOtp != null)
            {
                if (OtpService.EnvoyerOtpParEmail(emailAdmin, codeOtp, nomAdmin))
                {
                    MessageBox.Show($"Un code de vérification a été envoyé à {emailAdmin}",
                                   "Code envoyé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'envoi du code. Veuillez réessayer.",
                                   "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Erreur lors de la génération du code.",
                               "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            string codeOtp = tbCodeOtp.Text.Trim();

            if (string.IsNullOrEmpty(codeOtp))
            {
                MessageBox.Show("Veuillez saisir le code OTP.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (codeOtp.Length != 6)
            {
                MessageBox.Show("Le code OTP doit contenir 6 chiffres.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (OtpService.VerifierOtp(idAdmin, codeOtp))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Code incorrect ou expiré.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbCodeOtp.Clear();
                tbCodeOtp.Focus();
            }
        }

        private void btnRenvoyer_Click(object sender, EventArgs e)
        {
            string codeOtp = OtpService.CreerOtp(idAdmin);

            if (codeOtp != null && OtpService.EnvoyerOtpParEmail(emailAdmin, codeOtp, nomAdmin))
            {
                MessageBox.Show("Un nouveau code a été envoyé.", "Code envoyé", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Erreur lors du renvoi du code.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
