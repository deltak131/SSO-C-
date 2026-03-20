namespace Gest_container.Vue
{
    partial class FormModifierIncident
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
            comboBoxNumeroContainer = new ComboBox();
            label4 = new Label();
            radioButtonNon = new RadioButton();
            radioButtonOui = new RadioButton();
            textBoxCommentaire = new TextBox();
            label3 = new Label();
            buttonAjoutUnIncident = new Button();
            label2 = new Label();
            comboBoxLibelleIncident = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // comboBoxNumeroContainer
            // 
            comboBoxNumeroContainer.FormattingEnabled = true;
            comboBoxNumeroContainer.Location = new Point(254, 141);
            comboBoxNumeroContainer.Name = "comboBoxNumeroContainer";
            comboBoxNumeroContainer.Size = new Size(121, 23);
            comboBoxNumeroContainer.TabIndex = 21;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(118, 301);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 20;
            label4.Text = "Urgent";
            // 
            // radioButtonNon
            // 
            radioButtonNon.AutoSize = true;
            radioButtonNon.Location = new Point(305, 301);
            radioButtonNon.Name = "radioButtonNon";
            radioButtonNon.Size = new Size(46, 19);
            radioButtonNon.TabIndex = 19;
            radioButtonNon.TabStop = true;
            radioButtonNon.Text = "non";
            radioButtonNon.UseVisualStyleBackColor = true;
            // 
            // radioButtonOui
            // 
            radioButtonOui.AutoSize = true;
            radioButtonOui.Location = new Point(251, 301);
            radioButtonOui.Name = "radioButtonOui";
            radioButtonOui.Size = new Size(42, 19);
            radioButtonOui.TabIndex = 18;
            radioButtonOui.TabStop = true;
            radioButtonOui.Text = "oui";
            radioButtonOui.UseVisualStyleBackColor = true;
            // 
            // textBoxCommentaire
            // 
            textBoxCommentaire.Location = new Point(251, 218);
            textBoxCommentaire.Name = "textBoxCommentaire";
            textBoxCommentaire.Size = new Size(431, 23);
            textBoxCommentaire.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(118, 221);
            label3.Name = "label3";
            label3.Size = new Size(78, 15);
            label3.TabIndex = 16;
            label3.Text = "commentaire";
            // 
            // buttonAjoutUnIncident
            // 
            buttonAjoutUnIncident.Location = new Point(182, 368);
            buttonAjoutUnIncident.Name = "buttonAjoutUnIncident";
            buttonAjoutUnIncident.Size = new Size(127, 25);
            buttonAjoutUnIncident.TabIndex = 15;
            buttonAjoutUnIncident.Text = "modifier";
            buttonAjoutUnIncident.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 143);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 14;
            label2.Text = "numero container";
            // 
            // comboBoxLibelleIncident
            // 
            comboBoxLibelleIncident.FormattingEnabled = true;
            comboBoxLibelleIncident.Location = new Point(251, 57);
            comboBoxLibelleIncident.Name = "comboBoxLibelleIncident";
            comboBoxLibelleIncident.Size = new Size(100, 23);
            comboBoxLibelleIncident.TabIndex = 13;
            comboBoxLibelleIncident.Text = "choisir";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 60);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 12;
            label1.Text = "libelle incident";
            // 
            // FormModifierIncident
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(800, 450);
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
            Name = "FormModifierIncident";
            Text = "FormModifierIncident";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxNumeroContainer;
        private Label label4;
        private RadioButton radioButtonNon;
        private RadioButton radioButtonOui;
        private TextBox textBoxCommentaire;
        private Label label3;
        private Button buttonAjoutUnIncident;
        private Label label2;
        private ComboBox comboBoxLibelleIncident;
        private Label label1;
    }
}