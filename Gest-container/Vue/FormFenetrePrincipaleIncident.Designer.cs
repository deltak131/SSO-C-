namespace Gest_container
{
    partial class FormFenetrePrincipaleIncident
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            ajouterUnIncidentToolStripMenuItem = new ToolStripMenuItem();
            consultationDincidentToolStripMenuItem = new ToolStripMenuItem();
            inspectionToolStripMenuItem = new ToolStripMenuItem();
            consultationDesInspectionToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ajouterUnIncidentToolStripMenuItem, consultationDincidentToolStripMenuItem, inspectionToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ajouterUnIncidentToolStripMenuItem
            // 
            ajouterUnIncidentToolStripMenuItem.Name = "ajouterUnIncidentToolStripMenuItem";
            ajouterUnIncidentToolStripMenuItem.Size = new Size(121, 20);
            ajouterUnIncidentToolStripMenuItem.Text = "Ajouter un incident";
            ajouterUnIncidentToolStripMenuItem.Click += ajouterUnIncidentToolStripMenuItem_Click;
            // 
            // consultationDincidentToolStripMenuItem
            // 
            consultationDincidentToolStripMenuItem.Name = "consultationDincidentToolStripMenuItem";
            consultationDincidentToolStripMenuItem.Size = new Size(143, 20);
            consultationDincidentToolStripMenuItem.Text = "Consultation d'incident";
            consultationDincidentToolStripMenuItem.Click += consultationDincidentToolStripMenuItem_Click;
            // 
            // inspectionToolStripMenuItem
            // 
            inspectionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { consultationDesInspectionToolStripMenuItem });
            inspectionToolStripMenuItem.Name = "inspectionToolStripMenuItem";
            inspectionToolStripMenuItem.Size = new Size(74, 20);
            inspectionToolStripMenuItem.Text = "Inspection";
            // 
            // consultationDesInspectionToolStripMenuItem
            // 
            consultationDesInspectionToolStripMenuItem.Name = "consultationDesInspectionToolStripMenuItem";
            consultationDesInspectionToolStripMenuItem.Size = new Size(219, 22);
            consultationDesInspectionToolStripMenuItem.Text = "consultation des inspection";
            consultationDesInspectionToolStripMenuItem.Click += consultationDesInspectionToolStripMenuItem_Click;
            // 
            // FormFenetrePrincipaleIncident
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormFenetrePrincipaleIncident";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GestionContainer";
            WindowState = FormWindowState.Maximized;
            Load += FormFenetrePrincipaleIncident_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem ajouterUnIncidentToolStripMenuItem;
        private ToolStripMenuItem consultationDincidentToolStripMenuItem;
        private ToolStripMenuItem inspectionToolStripMenuItem;
        private ToolStripMenuItem consultationDesInspectionToolStripMenuItem;
    }
}
