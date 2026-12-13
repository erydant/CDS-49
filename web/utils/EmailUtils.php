<?php

namespace utils;

use PHPMailer\PHPMailer\PHPMailer;
use PHPMailer\PHPMailer\Exception;

class EmailUtils
{
    /**
     * Envoie un email avec un template
     */
    static function sendEmailTemplate($to, $subject, $template, $data): bool
    {
        // Récupération des informations de configuration
        $config = include("configs.php");

        // Construction du message avec la librairie Template
        $message = Template::render("views/emails/$template.php", $data, false);

        // Création de l'instance PHPMailer (librairie doit être installée via Composer)
        $mail = new PHPMailer();
        $mail->isSMTP();
        $mail->Host = $config["MAIL_SERVER"] ?: 'localhost';
        $mail->SMTPAuth = false;
        $mail->Port = 1025;

        $mail->setFrom($config["FROM_EMAIL"], "Contact CDS 49");
        $mail->addAddress($to);
        $mail->Subject = $subject;
        $mail->Body = $message;
        $mail->isHTML(true);

        return $mail->send();
    }

    /**
     * Envoie un email simple avec un message texte
     */
    static function sendEmail($to, $subject, $message): bool
    {
        // Récupération des informations de configuration
        $config = include("configs.php");

        // Création de l'instance PHPMailer
        $mail = new PHPMailer(true);

        try {
            // Configuration du serveur SMTP
            $mail->isSMTP();
            $mail->Host = $config["MAIL_SERVER"] ?: 'localhost';
            $mail->SMTPAuth = false;
            $mail->Port = 1025;

            // Destinataires
            $mail->setFrom($config["FROM_EMAIL"], "CDS 49");
            $mail->addAddress($to);

            // Contenu
            $mail->isHTML(false);
            $mail->CharSet = 'UTF-8';
            $mail->Subject = $subject;
            $mail->Body = $message;

            return $mail->send();
        } catch (Exception $e) {
            throw new \Exception("Erreur d'envoi d'email: {$mail->ErrorInfo}");
        }
    }
}
