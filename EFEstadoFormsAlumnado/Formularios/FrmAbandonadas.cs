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
    public partial class FrmAbandonadas : Form
    {
        public FrmAbandonadas()
        {
            InitializeComponent();
            
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            
            Close();
        }

        private void btnBuscarLocalidadesPorIdProvincia_Click(object sender, EventArgs e)
        {
            if (txtIdProv.Text == "")
            {
                List<Localidade> Datos = Gestion.ObtenerLocalidadesAbandonadasPorIdProvincia("");
                lblNombreProvincia.Text = "Todo el estado";
                lblMensaje.Text = "Localidades abandonadas de todo el estado";
                dgv.DataSource = Datos
                    .Select(l => new
                    {
                        l.Id,
                        Localidad = l.Nombre,
                        l.IdProv,
                        Provincia = l.Provincia.Nombre
                    })
                    .ToList();
            }
            else
            {
                Provincia provincia = Gestion.ObtenerProvinciaPorId(txtIdProv.Text);
                if (provincia == null)
                {
                    lblNombreProvincia.Text = $"No existe ninguna provincia con el id {txtIdProv.Text}";
                    lblMensaje.Text = $"No existe ninguna provincia con el id {txtIdProv.Text}";
                    dgv.DataSource = null;
                    return;
                }

                List<Localidade> Datos = provincia.Localidades
                    .Where(l => l.NumHab == 0 || l.NumHab == null)
                    .OrderBy(l => l.Nombre)
                    .ToList();

                lblNombreProvincia.Text = provincia.Nombre;
                lblMensaje.Text = $"Localidades abandonas de {provincia.Nombre}";
                dgv.DataSource = Datos
                    .Select(l => new
                    {
                        l.Id,
                        l.Nombre
                    })
                    .ToList();
            }
        }

        private void FrmAbandonadas_Load(object sender, EventArgs e)
        {
            
        }
    }
}
