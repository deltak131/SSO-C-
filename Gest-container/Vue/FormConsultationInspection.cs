using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Gest_container.Models;

namespace Gest_container.Vue
{
    public partial class FormConsultationInspection : Form
    {
        private readonly GestContainerContext dbContext = new GestContainerContext();

        public FormConsultationInspection()
        {
            InitializeComponent();
        }

        private void FormConsultationInspection_Load(object sender, EventArgs e)
        {
            // Charger les inspections avec la relation vers le container
            //var inspections = dbContext.Inspections
            //    .Include(i => i.NumContainerNavigation)
            //    .Select(i => new
            //    {
            //        i.NumInspection,
            //        NumContainer = i.NumContainerNavigation != null ? i.NumContainerNavigation.NumContainer : i.NumContainer,
            //        DateInspection = i.DateInspection.HasValue ? i.DateInspection.Value.ToString("yyyy-MM-dd") : string.Empty,
            //        i.CommentairePostInspection,
            //        i.Avis,
            //        i.LibelleEtat,
            //        i.LibeleMotif
            //    })
            //    .ToList();

            dataGridViewInspection.AutoGenerateColumns = true;
            //dataGridViewInspection.DataSource = inspections;
        }
    }
}
