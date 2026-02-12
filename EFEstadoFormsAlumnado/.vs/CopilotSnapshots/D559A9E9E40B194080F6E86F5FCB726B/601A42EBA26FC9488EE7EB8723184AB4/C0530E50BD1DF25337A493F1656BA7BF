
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
    public partial class FrmConsultas : Form
    {
        public FrmConsultas()
        {
            InitializeComponent();

        }

       private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLocalidadesHabitadasPequeñas_Click(object sender, EventArgs e)
        {
            List<Localidade> localidades = Gestion.ObtenerLocalidadesMasPequeñas();
            int minHabitantes = localidades.FirstOrDefault()?.NumHab ?? 0;
            
            lblMensaje.Text = $"Las localidades más pequeñas tienen {minHabitantes} habitantes, ordenadas por provincia y nombre";
            
            dgv.DataSource = localidades
                .Select(l => new
                {
                    l.Nombre,
                    NombreProvincia = l.Provincia.Nombre
                })
                .ToList();
        }

        private void btnProvinciasPorHabitantes_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "Provincias ordenadas por habitantes - nombre con sus localidades y habitantes";
            
            dgv.DataSource = Gestion.ObtenerProvincias()
                .Select(p => new
                {
                    p.Nombre,
                    p.Id,
                    Localidades = p.Localidades.Count,
                    Abandonadas = p.Localidades.Count(l => l.NumHab == 0 || l.NumHab == null),
                    Habitantes = p.Localidades.Sum(l => l.NumHab ?? 0).ToString("N0")
                })
                .OrderByDescending(p => p.Habitantes)
                .ToList();
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}

