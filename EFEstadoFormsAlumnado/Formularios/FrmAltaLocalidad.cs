using CapaDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formularios
{
    public partial class FrmAltaLocalidad : Form
    {
        public FrmAltaLocalidad()
        {
            InitializeComponent();
        }

        private void btnAñadirLocalidad_Click(object sender, EventArgs e)
        {
            if (txtIdLocalidad.Text == "" || txtLocalidad.Text == "" || txtIdProv.Text == "")
            {
                MessageBox.Show("Debes rellenar los campos obligatorios (Id Localidad, Nombre y Id Provincia)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtIdLocalidad.Text, out int idLocalidad))
            {
                MessageBox.Show("El identificador de localidad debe ser un número entero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? numHab = null;
            if (txtNumHab.Text != "")
            {
                if (!int.TryParse(txtNumHab.Text, out int habitantes))
                {
                    MessageBox.Show("El número de habitantes debe ser un número entero o dejarse vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                numHab = habitantes;
            
            
            }

            string resultado = Gestion.AltaLocalidad(idLocalidad, txtLocalidad.Text, txtIdProv.Text.ToUpper(), numHab);
            MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            
            txtIdLocalidad.Text = "";
            txtLocalidad.Text = "";
            txtNumHab.Text = "";
            txtIdProv.Text = "";
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

