namespace AP3_AppliC
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Modele.Connexion.init();
            //Application.Run(new FormMenu());

            
            Modele.Connexion.init();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool continuerApplication = true;

            while (continuerApplication)
            {
                bool connected = false;

                // Boucle de connexion
                while (!connected)
                {
                    using (var formConnexion = new FormConnexion())
                    {
                        if (formConnexion.ShowDialog() == DialogResult.OK)
                        {
                            connected = true;

                            // Lancer le menu principal
                            using (var formMenu = new FormMenu())
                            {
                                var resultat = formMenu.ShowDialog();

                                // Si le formulaire retourne "Retry", on reboucle pour se reconnecter
                                if (resultat == DialogResult.Retry)
                                {
                                    connected = false; // Pour relancer la boucle de connexion
                                }
                                else
                                {
                                    // Sinon, on quitte l'application
                                    continuerApplication = false;
                                }
                            }
                        }
                        else
                        {
                            // L'utilisateur ferme le login → sortie de l'appli
                            continuerApplication = false;
                            connected = true; // Pour sortir de la boucle
                        }
                    }
                }
            }
        }

    }
}