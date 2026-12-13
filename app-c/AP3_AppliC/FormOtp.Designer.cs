namespace AP3_AppliC
{
    partial class FormOtp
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
            label1 = new Label();
            label2 = new Label();
            tbCodeOtp = new TextBox();
            btnRenvoyer = new Button();
            btnValider = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(72, 29);
            label1.Name = "label1";
            label1.Size = new Size(400, 20);
            label1.TabIndex = 0;
            label1.Text = "Un code de vérification a été envoyé à votre adresse email ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(111, 146);
            label2.Name = "label2";
            label2.Size = new Size(126, 20);
            label2.TabIndex = 1;
            label2.Text = "Saisissez le code :";
            // 
            // tbCodeOtp
            // 
            tbCodeOtp.Location = new Point(264, 146);
            tbCodeOtp.Name = "tbCodeOtp";
            tbCodeOtp.Size = new Size(182, 27);
            tbCodeOtp.TabIndex = 2;
            // 
            // btnRenvoyer
            // 
            btnRenvoyer.BackColor = Color.FromArgb(214, 40, 40);
            btnRenvoyer.FlatStyle = FlatStyle.Popup;
            btnRenvoyer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRenvoyer.ForeColor = Color.White;
            btnRenvoyer.Location = new Point(287, 250);
            btnRenvoyer.Name = "btnRenvoyer";
            btnRenvoyer.Size = new Size(185, 57);
            btnRenvoyer.TabIndex = 7;
            btnRenvoyer.Text = "Renvoyer le code";
            btnRenvoyer.UseVisualStyleBackColor = false;
            btnRenvoyer.Click += btnRenvoyer_Click;
            // 
            // btnValider
            // 
            btnValider.BackColor = Color.FromArgb(214, 40, 40);
            btnValider.FlatStyle = FlatStyle.Popup;
            btnValider.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnValider.ForeColor = Color.White;
            btnValider.Location = new Point(72, 250);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(188, 57);
            btnValider.TabIndex = 8;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = false;
            btnValider.Click += btnValider_Click;
            // 
            // FormOtp
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(529, 353);
            Controls.Add(btnValider);
            Controls.Add(btnRenvoyer);
            Controls.Add(tbCodeOtp);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormOtp";
            Text = "authentification mail";
            Load += FormOtp_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tbCodeOtp;
        private Button btnRenvoyer;
        private Button btnValider;
    }
}