namespace Gest_container.Vue
{
    partial class FormConsultationInspection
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
            groupBox1 = new GroupBox();
            dataGridViewInspection = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInspection).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridViewInspection);
            groupBox1.Location = new Point(383, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(405, 402);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Liste des inspection";
            // 
            // dataGridViewInspection
            // 
            dataGridViewInspection.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInspection.GridColor = SystemColors.WindowText;
            dataGridViewInspection.Location = new Point(6, 31);
            dataGridViewInspection.Name = "dataGridViewInspection";
            dataGridViewInspection.Size = new Size(393, 371);
            dataGridViewInspection.TabIndex = 0;
            // 
            // FormConsultationInspection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "FormConsultationInspection";
            Text = "FormConsultationInspection";
            Load += FormConsultationInspection_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInspection).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dataGridViewInspection;
    }
}