namespace Gest_container.Vue
{
    partial class FormConsultationIncident
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;



        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            modifier = new Button();
            supprimer = new Button();
            dataGridViewAfficherIncident = new DataGridView();
            groupBox1 = new GroupBox();
            labelChoisir = new Label();
            buttonSupprimer = new Button();
            buttonModifier = new Button();
            comboBoxChoixDuContainerAvecLequelleInteragir = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAfficherIncident).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(349, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(379, 341);
            dataGridView1.TabIndex = 0;
            // 
            // modifier
            // 
            modifier.Location = new Point(46, 384);
            modifier.Name = "modifier";
            modifier.Size = new Size(75, 23);
            modifier.TabIndex = 1;
            modifier.Text = "modifier";
            modifier.UseVisualStyleBackColor = true;
            // 
            // supprimer
            // 
            supprimer.Location = new Point(205, 384);
            supprimer.Name = "supprimer";
            supprimer.Size = new Size(75, 23);
            supprimer.TabIndex = 2;
            supprimer.Text = "supprimer";
            supprimer.UseVisualStyleBackColor = true;
            // 
            // dataGridViewAfficherIncident
            // 
            dataGridViewAfficherIncident.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAfficherIncident.Location = new Point(35, 239);
            dataGridViewAfficherIncident.Name = "dataGridViewAfficherIncident";
            dataGridViewAfficherIncident.Size = new Size(853, 162);
            dataGridViewAfficherIncident.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelChoisir);
            groupBox1.Controls.Add(buttonSupprimer);
            groupBox1.Controls.Add(buttonModifier);
            groupBox1.Controls.Add(comboBoxChoixDuContainerAvecLequelleInteragir);
            groupBox1.Location = new Point(35, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(853, 160);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // labelChoisir
            // 
            labelChoisir.AutoSize = true;
            labelChoisir.Location = new Point(86, 65);
            labelChoisir.Name = "labelChoisir";
            labelChoisir.Size = new Size(273, 15);
            labelChoisir.TabIndex = 3;
            labelChoisir.Text = "Choisissez un container a modifier ou supprimmer";
            // 
            // buttonSupprimer
            // 
            buttonSupprimer.Location = new Point(709, 124);
            buttonSupprimer.Name = "buttonSupprimer";
            buttonSupprimer.Size = new Size(75, 23);
            buttonSupprimer.TabIndex = 2;
            buttonSupprimer.Text = "Supprimer";
            buttonSupprimer.UseVisualStyleBackColor = true;
            buttonSupprimer.Click += buttonSupprimer_Click;
            // 
            // buttonModifier
            // 
            buttonModifier.Location = new Point(577, 124);
            buttonModifier.Name = "buttonModifier";
            buttonModifier.Size = new Size(75, 23);
            buttonModifier.TabIndex = 1;
            buttonModifier.Text = "Modifier";
            buttonModifier.UseVisualStyleBackColor = true;
            buttonModifier.Click += buttonModifier_Click;
            // 
            // comboBoxChoixDuContainerAvecLequelleInteragir
            // 
            comboBoxChoixDuContainerAvecLequelleInteragir.FormattingEnabled = true;
            comboBoxChoixDuContainerAvecLequelleInteragir.Location = new Point(36, 83);
            comboBoxChoixDuContainerAvecLequelleInteragir.Name = "comboBoxChoixDuContainerAvecLequelleInteragir";
            comboBoxChoixDuContainerAvecLequelleInteragir.Size = new Size(383, 23);
            comboBoxChoixDuContainerAvecLequelleInteragir.TabIndex = 0;
            // 
            // FormConsultationIncident
            // 
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(929, 431);
            Controls.Add(groupBox1);
            Controls.Add(dataGridViewAfficherIncident);
            Name = "FormConsultationIncident";
            Load += FormConsultationIncident_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAfficherIncident).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private DataGridView dataGridView1;
        private Button modifier;
        private Button supprimer;
        private DataGridView dataGridViewAfficherIncident;
        private GroupBox groupBox1;
        private Label labelChoisir;
        private Button buttonSupprimer;
        private Button buttonModifier;
        private ComboBox comboBoxChoixDuContainerAvecLequelleInteragir;
    }
}