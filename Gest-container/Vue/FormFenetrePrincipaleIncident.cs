using Gest_container.Vue;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Resources;

namespace Gest_container
{
    public partial class FormFenetrePrincipaleIncident : Form
    {
        public FormFenetrePrincipaleIncident()
        {
            InitializeComponent();
        }

        private Form _mdiChild;

        private Form MdiChild
        {
            get { return _mdiChild; }
            set
            {
                if (_mdiChild != null)
                {
                    _mdiChild.Dispose();
                }
                _mdiChild = value;
                _mdiChild.MdiParent = this;
                _mdiChild.MaximumSize = _mdiChild.Size;
                _mdiChild.MinimumSize = _mdiChild.Size;
                _mdiChild.Show();

            }
        }



        private void ajouterUnIncidentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MdiChild = new FormAjouterUnIncident();
        }

        private void consultationDincidentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MdiChild = new FormConsultationIncident();
        }

        private void FormFenetrePrincipaleIncident_Load(object sender, EventArgs e)
        {

        }

        private void consultationDesInspectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MdiChild = new FormConsultationInspection();
        }
    }
}
