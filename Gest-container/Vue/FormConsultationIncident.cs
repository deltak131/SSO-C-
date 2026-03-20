using Gest_container.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Gest_container.Vue
{
    public partial class FormConsultationIncident : Form
    {
        private  Declaration _laDeclaration;
        public FormConsultationIncident()
        {
            InitializeComponent();
            this.Load += FormConsultationIncident_Load;


        }



        GestContainerContext dbContext = new GestContainerContext();

        private void FormConsultationIncident_Load(object sender, EventArgs e)
        {


            // Charger les déclarations avec leurs relations (problème, container)
            var declarations = dbContext.Declarations
                .Include(d => d.CodeProblemeNavigation)
                .Include(d => d.NumContainerNavigation)
                .Select(d => new
                {
                    d.CodeDeclaration,
                    d.CommentaireDeclaration,
                    DateDeclaration = d.DateDeclaration.HasValue ? d.DateDeclaration.Value.ToString("yyyy-MM-dd") : string.Empty,
                    Urgence = d.Urgence == true ? "Oui" : "Non",
                    Traite = d.Traite == true ? "Oui" : "Non",
                    Probleme = d.CodeProblemeNavigation != null ? d.CodeProblemeNavigation.LibelleProbleme : string.Empty,
                    NumContainer = d.NumContainerNavigation != null ? d.NumContainerNavigation.NumContainer : (int?)null
                })
                .ToList();

            dataGridViewAfficherIncident.AutoGenerateColumns = true;
            dataGridViewAfficherIncident.DataSource = declarations;

            comboBoxChoixDuContainerAvecLequelleInteragir.DataSource = dbContext.Declarations.ToList<Declaration>();
            comboBoxChoixDuContainerAvecLequelleInteragir.DisplayMember = "CodeDeclaration";
            comboBoxChoixDuContainerAvecLequelleInteragir.Text = "selectionner un container";




            //if (selectedDeclaration != null)
            //{
            //    var container = dbContext.Dec
            //        .FirstOrDefault(c => c.NumContainer == selectedDeclaration.NumContainer);
            //    if (container != null)
            //    {
            //        labelAfficherLeNumContainer.Text = container.NumContainer.ToString();
            //    }
            //    else
            //    {
            //        labelAfficherLeNumContainer.Text = "Container non trouvé";
            //    }
            //}
        }

        private void buttonSupprimer_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Confirmer ?", "Info", MessageBoxButtons.OKCancel);

            if (result == DialogResult.OK)
            {
                Declaration selectedDeclaration = comboBoxChoixDuContainerAvecLequelleInteragir.SelectedItem as Declaration;

                dbContext.Declarations.Remove(selectedDeclaration);
                dbContext.SaveChanges();
            }


        }

        private void buttonModifier_Click(object sender, EventArgs e)
        {
            _laDeclaration = comboBoxChoixDuContainerAvecLequelleInteragir.SelectedItem as Declaration;
            if (_laDeclaration == null)
            {
                MessageBox.Show(
                "Veuillez sélectionner une déclaration.",   // message
                "Alerte",                                   // titre de la fenêtre
                MessageBoxButtons.OK,                       // bouton OK
                MessageBoxIcon.Warning);
            }
            else
            {
                FormModifierIncident form = new FormModifierIncident(_laDeclaration);
                form.Show();
            }
                
        }
    }
}
