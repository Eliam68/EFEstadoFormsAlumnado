using CapaDatos;
using Entidades;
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
    public partial class FrmBorrarLocalidades : Form
    {
        public FrmBorrarLocalidades()
        {
            InitializeComponent();
        }

        private void btnMostrarLocalidades_Click(object sender, EventArgs e)
        {
            Provincia Provincia = Gestion.ObtenerProvinciaPorId(txtIdProv.Text);
            if (Provincia == null)
            {
                lblMensaje.Text = $"No existe ninguna provincia con el identificador {txtIdProv.Text}";
                dgv.DataSource = null;
                return;
            }

            List<Localidade> Localidades = Gestion.ObtenerLocalidadesPorProvinciaYPrefijo(txtIdProv.Text, txtComienzaPor.Text);
            if (Localidades == null || Localidades.Count == 0)
            {
                lblMensaje.Text = $"{Provincia.Nombre} no tiene localidades que comiencen por {txtComienzaPor.Text}";
                dgv.DataSource = null;
                return;
            }

            lblMensaje.Text = $"Localidades de {Provincia.Nombre} que comienzan por {txtComienzaPor.Text}";
            dgv.DataSource = Localidades
                .Select(l => new
                {
                    l.Id,
                    l.Nombre,
                    Habitantes = (l.NumHab == null || l.NumHab == 0) ? "Abandonada" : l.NumHab.Value.ToString("N0")
                })
                .ToList();
        }

        private void btnBorrarLocalidades_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro de que desea borrar las localidades?",
                "Confirmar borrado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                string resultado = Gestion.BorrarLocalidadesPorProvinciaYPrefijo(txtIdProv.Text, txtComienzaPor.Text);
                lblMensaje.Text = resultado;
                dgv.DataSource = null;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

