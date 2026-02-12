using CapaDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace Formularios
{
    public partial class FrmProvincia : Form
    {

        public FrmProvincia()
        {
            InitializeComponent();
            cboProvincias.Items.AddRange(Gestion.ObtenerProvincias().ToArray());
            cboProvincias.DisplayMember = "Nombre";
        }


        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cboProvincias_SelectedIndexChanged(object sender, EventArgs e)
        {
            Provincia provinciaSeleccionada = (Provincia)cboProvincias.SelectedItem;
            lblIdProvincia.Text = provinciaSeleccionada.Id;
            int totalHabitantes = provinciaSeleccionada.Localidades.Sum(h => h.NumHab ?? 0);
            lblHabitantesProvincia.Text = totalHabitantes.ToString("N0");
            
            var localidadMayor = provinciaSeleccionada.Localidades.Where(l => l.NumHab > 0).OrderByDescending(l => l.NumHab).FirstOrDefault();
            lblLocalidadMayor.Text = localidadMayor?.Nombre ?? "No hay ninguna Habitada";
            
            if (provinciaSeleccionada.Localidades.Count == 0)
            {
                lblMensaje.Text = $"La provincia {provinciaSeleccionada.Nombre} no tiene localidades.";
            }
            else
            {
                lblMensaje.Text = $"Hay {provinciaSeleccionada.Localidades.Count().ToString()} localidades en {provinciaSeleccionada.Nombre}";
            }
                dgv.DataSource = provinciaSeleccionada.Localidades.OrderByDescending(l => l.NumHab ?? 0).Select(l => new
                {
                    l.Id,
                    l.Nombre,
                    Habitantes = (l.NumHab == null || l.NumHab == 0) ? "Abandonada" : l.NumHab.Value.ToString("N0")
                }).ToList();

        }

        private void FrmProvincia_Load(object sender, EventArgs e)
        {
           
        }

        private void lblIdProvincia_Click(object sender, EventArgs e)
        {

        }

        private void lblMensaje_Click(object sender, EventArgs e)
        {

        }

        private void lblLocalidadMayor_Click(object sender, EventArgs e)
        {

        }
    }
}
