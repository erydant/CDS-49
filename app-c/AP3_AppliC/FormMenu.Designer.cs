namespace AP3_AppliC
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            gestionDesElèvesToolStripMenuItem = new ToolStripMenuItem();
            listeToolStripMenuItem = new ToolStripMenuItem();
            inscriptionToolStripMenuItem = new ToolStripMenuItem();
            gestionDesConducteursToolStripMenuItem = new ToolStripMenuItem();
            listeToolStripMenuItem1 = new ToolStripMenuItem();
            ajoutToolStripMenuItem = new ToolStripMenuItem();
            modificationToolStripMenuItem = new ToolStripMenuItem();
            gestionDesForfaitsToolStripMenuItem = new ToolStripMenuItem();
            listeToolStripMenuItem3 = new ToolStripMenuItem();
            ajoutToolStripMenuItem1 = new ToolStripMenuItem();
            gestionDesVéhiculesToolStripMenuItem = new ToolStripMenuItem();
            listeToolStripMenuItem2 = new ToolStripMenuItem();
            ajoutToolStripMenuItem2 = new ToolStripMenuItem();
            modifiéToolStripMenuItem = new ToolStripMenuItem();
            gestionDesQuestionsToolStripMenuItem = new ToolStripMenuItem();
            listesuppressionToolStripMenuItem = new ToolStripMenuItem();
            ajoutToolStripMenuItem3 = new ToolStripMenuItem();
            modificationToolStripMenuItem1 = new ToolStripMenuItem();
            catégoriesToolStripMenuItem = new ToolStripMenuItem();
            listeSuppressionCatégoriesToolStripMenuItem = new ToolStripMenuItem();
            ajoutCatégorieToolStripMenuItem = new ToolStripMenuItem();
            modificationCatégorieToolStripMenuItem = new ToolStripMenuItem();
            planifierLeçonToolStripMenuItem = new ToolStripMenuItem();
            planifierLeçconToolStripMenuItem = new ToolStripMenuItem();
            consultationToolStripMenuItem = new ToolStripMenuItem();
            statistiquesToolStripMenuItem = new ToolStripMenuItem();
            seDéconnectéToolStripMenuItem = new ToolStripMenuItem();
            qUITTERToolStripMenuItem = new ToolStripMenuItem();
            panelPrincipal = new Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(214, 40, 40);
            menuStrip1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { gestionDesElèvesToolStripMenuItem, gestionDesConducteursToolStripMenuItem, gestionDesForfaitsToolStripMenuItem, gestionDesVéhiculesToolStripMenuItem, gestionDesQuestionsToolStripMenuItem, planifierLeçonToolStripMenuItem, statistiquesToolStripMenuItem, seDéconnectéToolStripMenuItem, qUITTERToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1256, 31);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // gestionDesElèvesToolStripMenuItem
            // 
            gestionDesElèvesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listeToolStripMenuItem, inscriptionToolStripMenuItem });
            gestionDesElèvesToolStripMenuItem.ForeColor = Color.White;
            gestionDesElèvesToolStripMenuItem.Name = "gestionDesElèvesToolStripMenuItem";
            gestionDesElèvesToolStripMenuItem.Size = new Size(71, 27);
            gestionDesElèvesToolStripMenuItem.Text = "Elèves";
            // 
            // listeToolStripMenuItem
            // 
            listeToolStripMenuItem.Name = "listeToolStripMenuItem";
            listeToolStripMenuItem.Size = new Size(424, 28);
            listeToolStripMenuItem.Text = "Liste, modification et Attribution de forfaits";
            listeToolStripMenuItem.Click += listeToolStripMenuItem_Click;
            // 
            // inscriptionToolStripMenuItem
            // 
            inscriptionToolStripMenuItem.Name = "inscriptionToolStripMenuItem";
            inscriptionToolStripMenuItem.Size = new Size(424, 28);
            inscriptionToolStripMenuItem.Text = "Inscription";
            inscriptionToolStripMenuItem.Click += inscriptionToolStripMenuItem_Click;
            // 
            // gestionDesConducteursToolStripMenuItem
            // 
            gestionDesConducteursToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listeToolStripMenuItem1, ajoutToolStripMenuItem, modificationToolStripMenuItem });
            gestionDesConducteursToolStripMenuItem.ForeColor = Color.White;
            gestionDesConducteursToolStripMenuItem.Name = "gestionDesConducteursToolStripMenuItem";
            gestionDesConducteursToolStripMenuItem.Size = new Size(102, 27);
            gestionDesConducteursToolStripMenuItem.Text = "Moniteurs";
            // 
            // listeToolStripMenuItem1
            // 
            listeToolStripMenuItem1.Name = "listeToolStripMenuItem1";
            listeToolStripMenuItem1.Size = new Size(191, 28);
            listeToolStripMenuItem1.Text = "Liste";
            listeToolStripMenuItem1.Click += listeToolStripMenuItem1_Click;
            // 
            // ajoutToolStripMenuItem
            // 
            ajoutToolStripMenuItem.Name = "ajoutToolStripMenuItem";
            ajoutToolStripMenuItem.Size = new Size(191, 28);
            ajoutToolStripMenuItem.Text = "Ajout";
            ajoutToolStripMenuItem.Click += ajoutToolStripMenuItem_Click;
            // 
            // modificationToolStripMenuItem
            // 
            modificationToolStripMenuItem.Name = "modificationToolStripMenuItem";
            modificationToolStripMenuItem.Size = new Size(191, 28);
            modificationToolStripMenuItem.Text = "Modification";
            modificationToolStripMenuItem.Click += modificationToolStripMenuItem_Click;
            // 
            // gestionDesForfaitsToolStripMenuItem
            // 
            gestionDesForfaitsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listeToolStripMenuItem3, ajoutToolStripMenuItem1 });
            gestionDesForfaitsToolStripMenuItem.ForeColor = Color.White;
            gestionDesForfaitsToolStripMenuItem.Name = "gestionDesForfaitsToolStripMenuItem";
            gestionDesForfaitsToolStripMenuItem.Size = new Size(81, 27);
            gestionDesForfaitsToolStripMenuItem.Text = "Forfaits";
            gestionDesForfaitsToolStripMenuItem.Click += gestionDesForfaitsToolStripMenuItem_Click;
            // 
            // listeToolStripMenuItem3
            // 
            listeToolStripMenuItem3.Name = "listeToolStripMenuItem3";
            listeToolStripMenuItem3.Size = new Size(245, 28);
            listeToolStripMenuItem3.Text = "Liste et Suppression";
            listeToolStripMenuItem3.Click += listeToolStripMenuItem3_Click;
            // 
            // ajoutToolStripMenuItem1
            // 
            ajoutToolStripMenuItem1.Name = "ajoutToolStripMenuItem1";
            ajoutToolStripMenuItem1.Size = new Size(245, 28);
            ajoutToolStripMenuItem1.Text = "Ajout";
            ajoutToolStripMenuItem1.Click += ajoutToolStripMenuItem1_Click;
            // 
            // gestionDesVéhiculesToolStripMenuItem
            // 
            gestionDesVéhiculesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listeToolStripMenuItem2, ajoutToolStripMenuItem2, modifiéToolStripMenuItem });
            gestionDesVéhiculesToolStripMenuItem.ForeColor = Color.White;
            gestionDesVéhiculesToolStripMenuItem.Name = "gestionDesVéhiculesToolStripMenuItem";
            gestionDesVéhiculesToolStripMenuItem.Size = new Size(95, 27);
            gestionDesVéhiculesToolStripMenuItem.Text = "Véhicules";
            // 
            // listeToolStripMenuItem2
            // 
            listeToolStripMenuItem2.Name = "listeToolStripMenuItem2";
            listeToolStripMenuItem2.Size = new Size(227, 28);
            listeToolStripMenuItem2.Text = "Liste et archivage";
            listeToolStripMenuItem2.Click += listeToolStripMenuItem2_Click;
            // 
            // ajoutToolStripMenuItem2
            // 
            ajoutToolStripMenuItem2.Name = "ajoutToolStripMenuItem2";
            ajoutToolStripMenuItem2.Size = new Size(227, 28);
            ajoutToolStripMenuItem2.Text = "ajout";
            ajoutToolStripMenuItem2.Click += ajoutToolStripMenuItem2_Click;
            // 
            // modifiéToolStripMenuItem
            // 
            modifiéToolStripMenuItem.Name = "modifiéToolStripMenuItem";
            modifiéToolStripMenuItem.Size = new Size(227, 28);
            modifiéToolStripMenuItem.Text = "modifié";
            modifiéToolStripMenuItem.Click += modifiéToolStripMenuItem_Click;
            // 
            // gestionDesQuestionsToolStripMenuItem
            //
            gestionDesQuestionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listesuppressionToolStripMenuItem, ajoutToolStripMenuItem3, modificationToolStripMenuItem1, catégoriesToolStripMenuItem });
            gestionDesQuestionsToolStripMenuItem.ForeColor = Color.White;
            gestionDesQuestionsToolStripMenuItem.Name = "gestionDesQuestionsToolStripMenuItem";
            gestionDesQuestionsToolStripMenuItem.Size = new Size(100, 27);
            gestionDesQuestionsToolStripMenuItem.Text = "Questions";
            // 
            // listesuppressionToolStripMenuItem
            // 
            listesuppressionToolStripMenuItem.Name = "listesuppressionToolStripMenuItem";
            listesuppressionToolStripMenuItem.Size = new Size(225, 28);
            listesuppressionToolStripMenuItem.Text = "Liste/suppression";
            listesuppressionToolStripMenuItem.Click += listesuppressionToolStripMenuItem_Click;
            // 
            // ajoutToolStripMenuItem3
            // 
            ajoutToolStripMenuItem3.Name = "ajoutToolStripMenuItem3";
            ajoutToolStripMenuItem3.Size = new Size(225, 28);
            ajoutToolStripMenuItem3.Text = "ajout";
            ajoutToolStripMenuItem3.Click += ajoutToolStripMenuItem3_Click;
            // 
            // modificationToolStripMenuItem1
            //
            modificationToolStripMenuItem1.Name = "modificationToolStripMenuItem1";
            modificationToolStripMenuItem1.Size = new Size(225, 28);
            modificationToolStripMenuItem1.Text = "modification";
            modificationToolStripMenuItem1.Click += modificationToolStripMenuItem1_Click;
            //
            // catégoriesToolStripMenuItem
            //
            catégoriesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listeSuppressionCatégoriesToolStripMenuItem, ajoutCatégorieToolStripMenuItem, modificationCatégorieToolStripMenuItem });
            catégoriesToolStripMenuItem.Name = "catégoriesToolStripMenuItem";
            catégoriesToolStripMenuItem.Size = new Size(225, 28);
            catégoriesToolStripMenuItem.Text = "Thèmes";
            //
            // listeSuppressionCatégoriesToolStripMenuItem
            //
            listeSuppressionCatégoriesToolStripMenuItem.Name = "listeSuppressionCatégoriesToolStripMenuItem";
            listeSuppressionCatégoriesToolStripMenuItem.Size = new Size(225, 28);
            listeSuppressionCatégoriesToolStripMenuItem.Text = "Liste/suppression";
            listeSuppressionCatégoriesToolStripMenuItem.Click += ListeSuppressionCatégoriesToolStripMenuItem_Click;
            //
            // ajoutCatégorieToolStripMenuItem
            //
            ajoutCatégorieToolStripMenuItem.Name = "ajoutCatégorieToolStripMenuItem";
            ajoutCatégorieToolStripMenuItem.Size = new Size(225, 28);
            ajoutCatégorieToolStripMenuItem.Text = "Ajout";
            ajoutCatégorieToolStripMenuItem.Click += AjoutCatégorieToolStripMenuItem_Click;
            //
            // modificationCatégorieToolStripMenuItem
            //
            modificationCatégorieToolStripMenuItem.Name = "modificationCatégorieToolStripMenuItem";
            modificationCatégorieToolStripMenuItem.Size = new Size(225, 28);
            modificationCatégorieToolStripMenuItem.Text = "Modification";
            modificationCatégorieToolStripMenuItem.Click += ModificationCatégorieToolStripMenuItem_Click;
            // 
            // planifierLeçonToolStripMenuItem
            // 
            planifierLeçonToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { planifierLeçconToolStripMenuItem, consultationToolStripMenuItem });
            planifierLeçonToolStripMenuItem.ForeColor = Color.White;
            planifierLeçonToolStripMenuItem.Name = "planifierLeçonToolStripMenuItem";
            planifierLeçonToolStripMenuItem.Size = new Size(132, 27);
            planifierLeçonToolStripMenuItem.Text = "Planifier leçon";
            // 
            // planifierLeçconToolStripMenuItem
            // 
            planifierLeçconToolStripMenuItem.Name = "planifierLeçconToolStripMenuItem";
            planifierLeçconToolStripMenuItem.Size = new Size(202, 28);
            planifierLeçconToolStripMenuItem.Text = "planifier leçon";
            planifierLeçconToolStripMenuItem.Click += planifierLeçconToolStripMenuItem_Click;
            // 
            // consultationToolStripMenuItem
            // 
            consultationToolStripMenuItem.Name = "consultationToolStripMenuItem";
            consultationToolStripMenuItem.Size = new Size(202, 28);
            consultationToolStripMenuItem.Text = "consultation";
            consultationToolStripMenuItem.Click += consultationToolStripMenuItem_Click;
            // 
            // statistiquesToolStripMenuItem
            // 
            statistiquesToolStripMenuItem.ForeColor = Color.White;
            statistiquesToolStripMenuItem.Name = "statistiquesToolStripMenuItem";
            statistiquesToolStripMenuItem.Size = new Size(111, 27);
            statistiquesToolStripMenuItem.Text = "Statistiques";
            statistiquesToolStripMenuItem.Click += statistiquesToolStripMenuItem_Click;
            // 
            // seDéconnectéToolStripMenuItem
            // 
            seDéconnectéToolStripMenuItem.ForeColor = Color.White;
            seDéconnectéToolStripMenuItem.Name = "seDéconnectéToolStripMenuItem";
            seDéconnectéToolStripMenuItem.Size = new Size(136, 27);
            seDéconnectéToolStripMenuItem.Text = "Se déconnecté";
            seDéconnectéToolStripMenuItem.Click += seDéconnectéToolStripMenuItem_Click;
            // 
            // qUITTERToolStripMenuItem
            // 
            qUITTERToolStripMenuItem.ForeColor = Color.White;
            qUITTERToolStripMenuItem.Name = "qUITTERToolStripMenuItem";
            qUITTERToolStripMenuItem.Size = new Size(92, 27);
            qUITTERToolStripMenuItem.Text = "QUITTER";
            qUITTERToolStripMenuItem.Click += qUITTERToolStripMenuItem_Click;
            // 
            // panelPrincipal
            // 
            panelPrincipal.BackColor = Color.FromArgb(43, 43, 45);
            panelPrincipal.BackgroundImage = Properties.Resources.ChatGPT_Image_19_sept__2025__13_51_41;
            panelPrincipal.BackgroundImageLayout = ImageLayout.Zoom;
            panelPrincipal.BorderStyle = BorderStyle.Fixed3D;
            panelPrincipal.Location = new Point(-15, 28);
            panelPrincipal.Margin = new Padding(4, 5, 4, 5);
            panelPrincipal.Name = "panelPrincipal";
            panelPrincipal.Size = new Size(1287, 742);
            panelPrincipal.TabIndex = 1;
            panelPrincipal.Paint += panelPrincipal_Paint;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1256, 733);
            ControlBox = false;
            Controls.Add(panelPrincipal);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMenu";
            Text = "CDS 49 Administration";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem gestionDesElèvesToolStripMenuItem;
        private ToolStripMenuItem listeToolStripMenuItem;
        private ToolStripMenuItem inscriptionToolStripMenuItem;
        private ToolStripMenuItem gestionDesConducteursToolStripMenuItem;
        private ToolStripMenuItem listeToolStripMenuItem1;
        private ToolStripMenuItem ajoutToolStripMenuItem;
        private ToolStripMenuItem qUITTERToolStripMenuItem;
        private Panel panelPrincipal;
        private ToolStripMenuItem gestionDesForfaitsToolStripMenuItem;
        private ToolStripMenuItem listeToolStripMenuItem3;
        private ToolStripMenuItem modificationToolStripMenuItem;
        private ToolStripMenuItem ajoutToolStripMenuItem1;
        private ToolStripMenuItem seDéconnectéToolStripMenuItem;
        private ToolStripMenuItem statistiquesToolStripMenuItem;
        private ToolStripMenuItem gestionDesVéhiculesToolStripMenuItem;
        private ToolStripMenuItem listeToolStripMenuItem2;
        private ToolStripMenuItem ajoutToolStripMenuItem2;
        private ToolStripMenuItem modifiéToolStripMenuItem;
        private ToolStripMenuItem planifierLeçonToolStripMenuItem;
        private ToolStripMenuItem planifierLeçconToolStripMenuItem;
        private ToolStripMenuItem consultationToolStripMenuItem;
        private ToolStripMenuItem gestionDesQuestionsToolStripMenuItem;
        private ToolStripMenuItem listesuppressionToolStripMenuItem;
        private ToolStripMenuItem ajoutToolStripMenuItem3;
        private ToolStripMenuItem modificationToolStripMenuItem1;
        private ToolStripMenuItem catégoriesToolStripMenuItem;
        private ToolStripMenuItem listeSuppressionCatégoriesToolStripMenuItem;
        private ToolStripMenuItem ajoutCatégorieToolStripMenuItem;
        private ToolStripMenuItem modificationCatégorieToolStripMenuItem;
    }
}