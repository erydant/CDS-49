using AP3_AppliC.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AP3_AppliC
{
    public static class Controleur
    {
        /// <summary>
        /// méthode qui retourne vrai ou faux selon la validité du format d'un email passé en paramètres
        /// </summary>
        /// <param name="mail"></param>
        /// <returns></returns>
        public static bool ValidMail(string mail)
        {

            string pattern = @"^([a-zA-Z0-9_\.]+)@([a-zA-Z0-9_\-]+)\.([\w]{2,4})$";
            Regex r1 = new Regex(pattern);
            return r1.IsMatch(mail);
        }


        /// <summary>
        /// permet l'envoi d'un mail sur le serveur smtp mis en place pour l'AP
        /// </summary>
        /// <param name="dest"></param>
        public static void CreationEmail(string dest, string nom, string prenom)
        {
            string to = dest;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "CDS 49 : AJOUT D'UN MONITEUR";
            message.Body = "Bonjour " + nom + " " + prenom + ",\n\nNous validons la création de votre compte en tant que nouveau moniteur du CDS 49.\n\nBien Cordialement,\n\nChevrollier Driving School49";
            SmtpClient client = new SmtpClient();

            client.Host = "mail.dombtsig.local";
            client.Port = 1025;

            // Credentials are necessary if the server requires the client
            // to authenticate before it will send email on the client's behalf.
            client.UseDefaultCredentials = true;

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in CreateEmail(): {0}", ex.ToString());
            }
        }
        public static void CreationEmailEleve(string dest, string nom, string prenom, string mdp, DateOnly dateNaissance, string tel, ICollection<Forfait> forfaits)
        {
            string to = dest;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "CDS 49 : AJOUT D'UN ELEVE";

            // Créer la liste des forfaits
            string listeForfaits = "";
            if (forfaits != null && forfaits.Count > 0)
            {
                foreach (var forfait in forfaits)
                {
                    listeForfaits += "  - " + forfait.Libelleforfait + "\n";
                }
            }
            else
            {
                listeForfaits = "  Aucun forfait sélectionné\n";
            }

            message.Body = $"Bonjour {nom} {prenom},\n\n" +
                           $"Voici les informations concernant votre compte.\n\n" +
                           $"Nom : {nom}\n" +
                           $"Prénom : {prenom}\n" +
                           $"Email : {dest}\n" +
                           $"Mot de passe : {mdp}\n" +
                           $"Numéro de téléphone : {tel}\n" +
                           $"Date de naissance : {dateNaissance:dd/MM/yyyy}\n\n" +
                           $"Forfaits choisis :\n{listeForfaits}\n" +
                           $"Cordialement,\n" +
                           $"Chevrollier Driving School49";

            SmtpClient client = new SmtpClient();
            client.Host = "mail.dombtsig.local";
            client.Port = 1025;
            client.UseDefaultCredentials = true;

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in CreateEmail(): {0}", ex.ToString());
            }
        }
        /// <summary>
        /// Envoie un email de notification d'annulation de leçon à l'élève
        /// </summary>
        /// <param name="dest">Email de l'élève</param>
        /// <param name="nomEleve">Nom de l'élève</param>
        /// <param name="prenomEleve">Prénom de l'élève</param>
        /// <param name="dateHeureLecon">Date et heure de la leçon annulée</param>
        /// <param name="nomMoniteur">Nom complet du moniteur</param>
        /// <param name="vehicule">Immatriculation du véhicule</param>
        /// <param name="lieu">Lieu de rendez-vous</param>
        public static void EmailAnnulationLecon(string dest, string nomEleve, string prenomEleve,
            DateTime dateHeureLecon, string nomMoniteur, string vehicule, string lieu)
        {
            string to = dest;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "CDS 49 : ANNULATION DE VOTRE LEÇON DE CONDUITE";

            message.Body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='background-color: #f8d7da; border: 1px solid #f5c6cb; border-radius: 5px; padding: 20px; margin: 20px 0;'>
                            <h2 style='color: #721c24; margin-top: 0;'>❌ Annulation de leçon</h2>
                            <p>Bonjour <strong>{prenomEleve} {nomEleve}</strong>,</p>
                            <p>Nous vous informons que votre leçon de conduite a été <strong style='color: #721c24;'>annulée</strong>.</p>
                        </div>

                        <div style='background-color: #f8f9fa; border-left: 4px solid #e74c3c; padding: 15px; margin: 20px 0;'>
                            <h3 style='color: #333; margin-top: 0;'>Détails de la leçon annulée :</h3>
                            <p style='margin: 8px 0;'><strong>📅 Date :</strong> {dateHeureLecon:dddd dd MMMM yyyy}</p>
                            <p style='margin: 8px 0;'><strong>🕐 Heure :</strong> {dateHeureLecon:HH:mm}</p>
                            <p style='margin: 8px 0;'><strong>👨‍🏫 Moniteur :</strong> {nomMoniteur}</p>
                            <p style='margin: 8px 0;'><strong>🚗 Véhicule :</strong> {vehicule}</p>
                            <p style='margin: 8px 0;'><strong>📍 Lieu de RDV :</strong> {lieu}</p>
                        </div>

                        <div style='background-color: #d1ecf1; border: 1px solid #bee5eb; border-radius: 5px; padding: 15px; margin: 20px 0;'>
                            <p style='margin: 0;'><strong>ℹ️ Information :</strong></p>
                            <p style='margin: 8px 0 0 0;'>Si vous souhaitez replanifier une leçon, n'hésitez pas à nous contacter.</p>
                        </div>

                        <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;'/>
            
                        <p>Cordialement,<br/>
                        <strong>Chevrollier Driving School 49</strong></p>
                    </body>
                    </html>
                ";

            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.Host = "mail.dombtsig.local";
            client.Port = 1025;
            client.UseDefaultCredentials = true;

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in EmailAnnulationLecon(): {0}", ex.ToString());
            }
        }

        public static void EmailAjoutLecon(string dest, string nomEleve, string prenomEleve,
            DateTime dateHeureLecon, string nomMoniteur, string vehicule, string lieu)
        {
            string to = dest;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "CDS 49 : NOUVELLE LEÇON DE CONDUITE PLANIFIÉE";

            message.Body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='background-color: #d4edda; border: 1px solid #c3e6cb; border-radius: 5px; padding: 20px; margin: 20px 0;'>
                            <h2 style='color: #155724; margin-top: 0;'>✅ Nouvelle leçon planifiée</h2>
                            <p>Bonjour <strong>{prenomEleve} {nomEleve}</strong>,</p>
                            <p>Nous vous informons qu'une leçon de conduite a été <strong style='color: #155724;'>planifiée</strong>.</p>
                        </div>

                        <div style='background-color: #f8f9fa; border-left: 4px solid #28a745; padding: 15px; margin: 20px 0;'>
                            <h3 style='color: #333; margin-top: 0;'>Détails de la leçon planifiée :</h3>
                            <p style='margin: 8px 0;'><strong>📅 Date :</strong> {dateHeureLecon:dddd dd MMMM yyyy}</p>
                            <p style='margin: 8px 0;'><strong>🕐 Heure :</strong> {dateHeureLecon:HH:mm}</p>
                            <p style='margin: 8px 0;'><strong>👨‍🏫 Moniteur :</strong> {nomMoniteur}</p>
                            <p style='margin: 8px 0;'><strong>🚗 Véhicule :</strong> {vehicule}</p>
                            <p style='margin: 8px 0;'><strong>📍 Lieu de RDV :</strong> {lieu}</p>
                        </div>

                        <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;'/>

                        <p>Cordialement,<br/>
                        <strong>Chevrollier Driving School 49</strong></p>
                    </body>
                    </html>
                ";

            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.Host = "mail.dombtsig.local";
            client.Port = 1025;
            client.UseDefaultCredentials = true;

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in EmailAnnulationLecon(): {0}", ex.ToString());
            }
        }

        /// <summary>
        /// Envoie un email de notification de modification de leçon à l'élève
        /// </summary>
        public static void EmailModificationLecon(string dest, string nomEleve, string prenomEleve,
            DateTime ancienneDateHeure, DateTime nouvelleDateHeure, string nomMoniteur, string vehicule, string lieu)
        {
            string to = dest;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "CDS 49 : MODIFICATION DE VOTRE LEÇON DE CONDUITE";

            message.Body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='background-color: #fff3cd; border: 1px solid #ffeaa7; border-radius: 5px; padding: 20px; margin: 20px 0;'>
                            <h2 style='color: #856404; margin-top: 0;'>⚠️ Modification de leçon</h2>
                            <p>Bonjour <strong>{prenomEleve} {nomEleve}</strong>,</p>
                            <p>Nous vous informons que le créneau de votre leçon de conduite a été <strong style='color: #856404;'>modifié</strong>.</p>
                        </div>

                        <div style='background-color: #f8d7da; border-left: 4px solid #dc3545; padding: 15px; margin: 20px 0;'>
                            <h3 style='color: #721c24; margin-top: 0;'>❌ Ancien créneau :</h3>
                            <p style='margin: 8px 0;'><strong>📅 Date :</strong> {ancienneDateHeure:dddd dd MMMM yyyy}</p>
                            <p style='margin: 8px 0;'><strong>🕐 Heure :</strong> {ancienneDateHeure:HH:mm}</p>
                        </div>

                        <div style='background-color: #d1ecf1; border-left: 4px solid #17a2b8; padding: 15px; margin: 20px 0;'>
                            <h3 style='color: #0c5460; margin-top: 0;'>✅ Nouveau créneau :</h3>
                            <p style='margin: 8px 0;'><strong>📅 Date :</strong> {nouvelleDateHeure:dddd dd MMMM yyyy}</p>
                            <p style='margin: 8px 0;'><strong>🕐 Heure :</strong> {nouvelleDateHeure:HH:mm}</p>
                            <p style='margin: 8px 0;'><strong>👨‍🏫 Moniteur :</strong> {nomMoniteur}</p>
                            <p style='margin: 8px 0;'><strong>🚗 Véhicule :</strong> {vehicule}</p>
                            <p style='margin: 8px 0;'><strong>📍 Lieu de RDV :</strong> {lieu}</p>
                        </div>

                        <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;'/>

                        <p>Pour toute question, n'hésitez pas à nous contacter.</p>
                        <p>Merci de votre compréhension,<br/>
                        <strong>Chevrollier Driving School 49</strong></p>
                    </body>
                    </html>
                ";

            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.Host = "mail.dombtsig.local";
            client.Port = 1025;
            client.UseDefaultCredentials = true;

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in EmailModificationLecon(): {0}", ex.ToString());
            }
        }

        /// <summary>
        /// Envoie un email avec la facture en pièce jointe
        /// </summary>
        /// <param name="dest">Email de l'élève</param>
        /// <param name="nomEleve">Nom de l'élève</param>
        /// <param name="prenomEleve">Prénom de l'élève</param>
        /// <param name="montantTotal">Montant total de la facture</param>
        /// <param name="cheminPDF">Chemin du fichier PDF à attacher</param>
        public static void EnvoyerEmailFacture(string dest, string nomEleve, string prenomEleve,
            decimal montantTotal, string cheminPDF)
        {
            try
            {
                string to = dest;
                string from = "admin.chevrollier.driving.school49@cds49.com";

                using (MailMessage message = new MailMessage(from, to))
                {
                    message.Subject = "CDS 49 : VOTRE FACTURE / BILAN FINANCIER";

                    message.Body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='background-color: #2980b9; border-radius: 5px; padding: 20px; margin: 20px 0;'>
                            <h2 style='color: white; margin-top: 0;'>📄 Votre facture est disponible</h2>
                            <p style='color: white;'>Bonjour <strong>{prenomEleve} {nomEleve}</strong>,</p>
                            <p style='color: white;'>Veuillez trouver ci-joint votre facture détaillée pour votre formation à la conduite.</p>
                        </div>

                        <div style='background-color: #f8f9fa; border-left: 4px solid #2980b9; padding: 15px; margin: 20px 0;'>
                            <h3 style='color: #333; margin-top: 0;'>Récapitulatif</h3>
                            <p style='margin: 8px 0;'><strong>Montant total :</strong> {montantTotal:F2} €</p>
                            <p style='margin: 8px 0;'><strong>Date d'émission :</strong> {DateTime.Now:dd/MM/yyyy}</p>
                        </div>

                        <div style='background-color: #d1ecf1; border: 1px solid #bee5eb; border-radius: 5px; padding: 15px; margin: 20px 0;'>
                            <p style='margin: 0;'><strong>ℹ️ Information :</strong></p>
                            <p style='margin: 8px 0 0 0;'>Cette facture récapitule l'ensemble des frais engagés pour votre formation (forfaits, heures supplémentaires).</p>
                            <p style='margin: 8px 0 0 0;'>Pour toute question, n'hésitez pas à nous contacter.</p>
                        </div>

                        <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;'/>

                        <p>Cordialement,<br/>
                        <strong>Chevrollier Driving School 49</strong><br/>
                        Auto-École - Formation à la conduite<br/>
                        📧 contact@cds49.com | ☎️ 02 41 XX XX XX</p>
                    </body>
                    </html>
                ";

                    message.IsBodyHtml = true;

                    // Attacher le fichier PDF s'il existe
                    if (System.IO.File.Exists(cheminPDF))
                    {
                        using (Attachment attachment = new Attachment(cheminPDF))
                        {
                            attachment.ContentDisposition.Inline = false;
                            attachment.ContentDisposition.DispositionType = System.Net.Mime.DispositionTypeNames.Attachment;
                            message.Attachments.Add(attachment);

                            // Envoyer l'email avec la pièce jointe
                            using (SmtpClient client = new SmtpClient())
                            {
                                client.Host = "mail.dombtsig.local";
                                client.Port = 1025;
                                client.UseDefaultCredentials = true;
                                client.Send(message);
                            }
                        }
                    }
                    else
                    {
                        throw new System.IO.FileNotFoundException($"Le fichier PDF n'existe pas : {cheminPDF}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in EnvoyerEmailFacture(): {0}", ex.ToString());
                throw; // Relancer l'exception pour que l'appelant sache que l'envoi a échoué
            }
        }

        /// <summary>
        /// Envoie un email de notification d'archivage à l'élève
        /// </summary>
        /// <param name="dest">Email de l'élève</param>
        /// <param name="nomEleve">Nom de l'élève</param>
        /// <param name="prenomEleve">Prénom de l'élève</param>
        public static void EmailArchivageEleve(string dest, string nomEleve, string prenomEleve)
        {
            string to = dest;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "CDS 49 : ARCHIVAGE DE VOTRE COMPTE";

            message.Body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='background-color: #f8d7da; border: 1px solid #f5c6cb; border-radius: 5px; padding: 20px; margin: 20px 0;'>
                            <h2 style='color: #721c24; margin-top: 0;'>📦 Archivage de votre compte</h2>
                            <p>Bonjour <strong>{prenomEleve} {nomEleve}</strong>,</p>
                            <p>Nous vous informons que votre compte élève au sein de notre auto-école a été <strong style='color: #721c24;'>archivé</strong>.</p>
                        </div>

                        <div style='background-color: #f8f9fa; border-left: 4px solid #dc3545; padding: 15px; margin: 20px 0;'>
                            <h3 style='color: #333; margin-top: 0;'>Que signifie l'archivage ?</h3>
                            <p style='margin: 8px 0;'>• Votre compte n'est plus actif</p>
                            <p style='margin: 8px 0;'>• Vous ne pourrez plus accéder à votre espace élève</p>
                            <p style='margin: 8px 0;'>• Vos données restent conservées dans nos archives</p>
                        </div>

                        <div style='background-color: #d1ecf1; border: 1px solid #bee5eb; border-radius: 5px; padding: 15px; margin: 20px 0;'>
                            <p style='margin: 0;'><strong>ℹ️ Information :</strong></p>
                            <p style='margin: 8px 0 0 0;'>Si vous pensez qu'il s'agit d'une erreur ou si vous souhaitez réactiver votre compte, n'hésitez pas à nous contacter.</p>
                        </div>

                        <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;'/>

                        <p>Nous vous remercions pour la confiance que vous nous avez accordée.</p>
                        <p>Cordialement,<br/>
                        <strong>Chevrollier Driving School 49</strong><br/>
                        Auto-École - Formation à la conduite<br/>
                        📧 contact@cds49.com | ☎️ 02 41 XX XX XX</p>
                    </body>
                    </html>
                ";

            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.Host = "mail.dombtsig.local";
            client.Port = 1025;
            client.UseDefaultCredentials = true;

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in EmailArchivageEleve(): {0}", ex.ToString());
            }
        }

        /// <summary>
        /// Envoie un email de notification de désarchivage à l'élève
        /// </summary>
        /// <param name="dest">Email de l'élève</param>
        /// <param name="nomEleve">Nom de l'élève</param>
        /// <param name="prenomEleve">Prénom de l'élève</param>
        public static void EmailDesarchivageEleve(string dest, string nomEleve, string prenomEleve)
        {
            string to = dest;
            string from = "admin.chevrollier.driving.school49@cds49.com";
            MailMessage message = new MailMessage(from, to);
            message.Subject = "CDS 49 : RÉACTIVATION DE VOTRE COMPTE";

            message.Body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='background-color: #d4edda; border: 1px solid #c3e6cb; border-radius: 5px; padding: 20px; margin: 20px 0;'>
                            <h2 style='color: #155724; margin-top: 0;'>✅ Réactivation de votre compte</h2>
                            <p>Bonjour <strong>{prenomEleve} {nomEleve}</strong>,</p>
                            <p>Nous avons le plaisir de vous informer que votre compte élève a été <strong style='color: #155724;'>réactivé</strong> !</p>
                        </div>

                        <div style='background-color: #f8f9fa; border-left: 4px solid #28a745; padding: 15px; margin: 20px 0;'>
                            <h3 style='color: #333; margin-top: 0;'>Que pouvez-vous faire maintenant ?</h3>
                            <p style='margin: 8px 0;'>• Vous pouvez à nouveau accéder à votre espace élève</p>
                            <p style='margin: 8px 0;'>• Toutes les fonctionnalités sont rétablies</p>
                            <p style='margin: 8px 0;'>• Vos informations et historique sont conservés</p>
                        </div>

                        <div style='background-color: #d1ecf1; border: 1px solid #bee5eb; border-radius: 5px; padding: 15px; margin: 20px 0;'>
                            <p style='margin: 0;'><strong>🔐 Connexion :</strong></p>
                            <p style='margin: 8px 0 0 0;'>Vous pouvez vous connecter à votre espace élève avec vos identifiants habituels.</p>
                            <p style='margin: 8px 0 0 0;'>En cas de problème de connexion, n'hésitez pas à nous contacter.</p>
                        </div>

                        <hr style='border: none; border-top: 1px solid #ddd; margin: 30px 0;'/>

                        <p>Nous sommes ravis de vous retrouver parmi nos élèves !</p>
                        <p>Cordialement,<br/>
                        <strong>Chevrollier Driving School 49</strong><br/>
                        Auto-École - Formation à la conduite<br/>
                        📧 contact@cds49.com | ☎️ 02 41 XX XX XX</p>
                    </body>
                    </html>
                ";

            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.Host = "mail.dombtsig.local";
            client.Port = 1025;
            client.UseDefaultCredentials = true;

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in EmailDesarchivageEleve(): {0}", ex.ToString());
            }
        }
    }
}
