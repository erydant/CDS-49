using AP3_AppliC;
using AP3_AppliC.Entities;
using BCrypt.Net;
using System;
using System.Linq;
using System.Net.Mail;
using System.Windows;

public static class OtpService
{
    private static Random random = new Random();

    // Générer un code OTP aléatoire à 6 chiffres
    public static string GenererCodeOtp()
    {
        return random.Next(100000, 999999).ToString();
    }

    // Hacher le code OTP avec bcrypt
    private static string HashCodeOtp(string codeOtp)
    {
        return BCrypt.Net.BCrypt.HashPassword(codeOtp);
    }

    // Vérifier si le code saisi correspond au hash stocké
    private static bool VerifierCodeOtp(string codeOtpSaisi, string hashStocke)
    {
        return BCrypt.Net.BCrypt.Verify(codeOtpSaisi, hashStocke);
    }

    // Créer un OTP pour un admin (stocke le hash en base)
    public static string CreerOtp(int idAdmin)
    {
        try
        {
            using (var context = new Ap3JjjContext())
            {
                // Invalider tous les OTP précédents non utilisés
                // FIX : Utiliser == false au lieu de !o.Utilise pour gérer les nullable
                var otpsPrecedents = context.Otps
                    .Where(o => o.IdAdmin == idAdmin && (o.Utilise == false || o.Utilise == null))
                    .ToList();

                foreach (var otp in otpsPrecedents)
                {
                    otp.Utilise = true;
                }

                // Générer le nouveau code
                string codeOtp = GenererCodeOtp();
                string codeOtpHash = HashCodeOtp(codeOtp);

                // Créer l'OTP (valide 5 minutes)
                var nouveauOtp = new Otp
                {
                    IdAdmin = idAdmin,
                    CodeOtp = codeOtpHash, // On stocke le hash bcrypt
                    DateCreation = DateTime.Now,
                    DateExpiration = DateTime.Now.AddMinutes(5),
                    Utilise = false
                };

                context.Otps.Add(nouveauOtp);
                context.SaveChanges();

                return codeOtp; // On retourne le code en clair pour l'envoyer par email
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la création de l'OTP : {ex.Message}");
            return null;
        }
    }

    // Vérifier un code OTP (en utilisant bcrypt)
    public static bool VerifierOtp(int idAdmin, string codeOtpSaisi)
    {
        try
        {
            using (var context = new Ap3JjjContext())
            {
                // FIX : Utiliser == false au lieu de !o.Utilise pour gérer les nullable
                var otp = context.Otps
                    .Where(o => o.IdAdmin == idAdmin
                             && (o.Utilise == false || o.Utilise == null)
                             && o.DateExpiration > DateTime.Now)
                    .FirstOrDefault();

                if (otp != null && VerifierCodeOtp(codeOtpSaisi, otp.CodeOtp))
                {
                    // Marquer comme utilisé
                    otp.Utilise = true;
                    context.SaveChanges();
                    return true;
                }

                return false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la vérification de l'OTP : {ex.Message}");
            return false;
        }
    }

    // Envoyer l'OTP par email (le code en clair est envoyé à l'utilisateur)
    public static bool EnvoyerOtpParEmail(string email, string codeOtp, string nomAdmin)
    {
        try
        {
            string to = email;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "Code de vérification - CDS 49";
            message.Body = $@"
            <h2>Code de vérification</h2>
            <p>Bonjour {nomAdmin},</p>
            <p>Votre code de vérification est : <strong style='font-size:24px;'>{codeOtp}</strong></p>
            <p>Ce code est valide pendant 5 minutes.</p>
            <p>Si vous n'avez pas demandé ce code, ignorez ce message.</p>
        ";
            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.Host = "mail.dombtsig.local";
            client.Port = 1025;
            client.UseDefaultCredentials = true;

            client.Send(message);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception lors de l'envoi de l'OTP : {0}", ex.ToString());
            return false;
        }
    }
}