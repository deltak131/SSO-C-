using Gest_container.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gest_container.Vue
{
    public partial class FormModifierIncident : Form
    {

        private Declaration _declaration;
        public FormModifierIncident()
        {
            InitializeComponent();
        }

        public FormModifierIncident(Declaration declaration)
        {
            InitializeComponent();
            _declaration = declaration;
        }
    }
}
