using Microsoft.EntityFrameworkCore;
using Gest_container.Models;

namespace Gest_container.Vue
{
    public partial class FormAjouterUnIncident : Form
    {
        public FormAjouterUnIncident()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        GestContainerContext dbContext = new GestContainerContext();

        private void AjouterUnIncident_Load(object sender, EventArgs e)
        {
            comboBoxLibelleIncident.DataSource = dbContext.Problemes.ToList<Probleme>();
            comboBoxLibelleIncident.DisplayMember = "libelleProbleme";
            comboBoxNumeroContainer.DataSource = dbContext.Containers.ToList<Container>();
            comboBoxNumeroContainer.DisplayMember = "NumContainer";
        }

        private void AjouterUnIncident_Click(object sender, EventArgs e)
        {
            Declaration declaration = new Declaration();
            declaration.CommentaireDeclaration = textBoxCommentaire.Text;
            declaration.DateDeclaration = DateOnly.FromDateTime(DateTime.Now);
            if (radioButtonOui.Checked == true)
            {
                declaration.Urgence = true;
            }
            else
            {
                declaration.Urgence = false;
            }
            declaration.CodeProbleme = (comboBoxLibelleIncident.SelectedItem as Probleme).CodeProbleme;
            declaration.NumContainer = (comboBoxNumeroContainer.SelectedItem as Models.Container).NumContainer;

            using (var gestContainerContext = new GestContainerContext())
            {
                gestContainerContext.Declarations.Add(declaration);
                gestContainerContext.SaveChanges();
            }

        }

    }
}
