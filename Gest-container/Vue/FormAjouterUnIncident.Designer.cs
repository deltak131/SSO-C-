namespace Gest_container.Vue
{
    partial class FormAjouterUnIncident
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
            comboBoxLibelleIncident = new ComboBox();
            label2 = new Label();
            buttonAjoutUnIncident = new Button();
            label3 = new Label();
            textBoxCommentaire = new TextBox();
            radioButtonOui = new RadioButton();
            radioButtonNon = new RadioButton();
            label4 = new Label();
            comboBoxNumeroContainer = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 33);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 0;
            label1.Text = "libelle incident";
            // 
            // comboBoxLibelleIncident
            // 
            comboBoxLibelleIncident.FormattingEnabled = true;
            comboBoxLibelleIncident.Location = new Point(174, 30);
            comboBoxLibelleIncident.Name = "comboBoxLibelleIncident";
            comboBoxLibelleIncident.Size = new Size(100, 23);
            comboBoxLibelleIncident.TabIndex = 1;
            comboBoxLibelleIncident.Text = "choisir";
            comboBoxLibelleIncident.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 116);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 2;
            label2.Text = "numero container";
            // 
            // buttonAjoutUnIncident
            // 
            buttonAjoutUnIncident.Location = new Point(105, 341);
            buttonAjoutUnIncident.Name = "buttonAjoutUnIncident";
            buttonAjoutUnIncident.Size = new Size(127, 25);
            buttonAjoutUnIncident.TabIndex = 4;
            buttonAjoutUnIncident.Text = "validé";
            buttonAjoutUnIncident.UseVisualStyleBackColor = true;
            buttonAjoutUnIncident.Click += AjouterUnIncident_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 194);
            label3.Name = "label3";
            label3.Size = new Size(78, 15);
            label3.TabIndex = 6;
            label3.Text = "commentaire";
            // 
            // textBoxCommentaire
            // 
            textBoxCommentaire.Location = new Point(174, 191);
            textBoxCommentaire.Name = "textBoxCommentaire";
            textBoxCommentaire.Size = new Size(431, 23);
            textBoxCommentaire.TabIndex = 7;
            // 
            // radioButtonOui
            // 
            radioButtonOui.AutoSize = true;
            radioButtonOui.Location = new Point(174, 274);
            radioButtonOui.Name = "radioButtonOui";
            radioButtonOui.Size = new Size(42, 19);
            radioButtonOui.TabIndex = 8;
            radioButtonOui.TabStop = true;
            radioButtonOui.Text = "oui";
            radioButtonOui.UseVisualStyleBackColor = true;
            // 
            // radioButtonNon
            // 
            radioButtonNon.AutoSize = true;
            radioButtonNon.Location = new Point(228, 274);
            radioButtonNon.Name = "radioButtonNon";
            radioButtonNon.Size = new Size(46, 19);
            radioButtonNon.TabIndex = 9;
            radioButtonNon.TabStop = true;
            radioButtonNon.Text = "non";
            radioButtonNon.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 274);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 10;
            label4.Text = "Urgent";
            // 
            // comboBoxNumeroContainer
            // 
            comboBoxNumeroContainer.FormattingEnabled = true;
            comboBoxNumeroContainer.Location = new Point(177, 114);
            comboBoxNumeroContainer.Name = "comboBoxNumeroContainer";
            comboBoxNumeroContainer.Size = new Size(121, 23);
            comboBoxNumeroContainer.TabIndex = 11;
            // 
            // FormAjouterUnIncident
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(856, 498);
            Controls.Add(comboBoxNumeroContainer);
            Controls.Add(label4);
            Controls.Add(radioButtonNon);
            Controls.Add(radioButtonOui);
            Controls.Add(textBoxCommentaire);
            Controls.Add(label3);
            Controls.Add(buttonAjoutUnIncident);
            Controls.Add(label2);
            Controls.Add(comboBoxLibelleIncident);
            Controls.Add(label1);
            Name = "FormAjouterUnIncident";
            Text = "AjouterUnIncidant";
            Load += AjouterUnIncident_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxLibelleIncident;
        private Label label2;
        private Button buttonAjoutUnIncident;
        private Label label3;
        private TextBox textBoxCommentaire;
        private RadioButton radioButtonOui;
        private RadioButton radioButtonNon;
        private Label label4;
        private ComboBox comboBoxNumeroContainer;
    }
}