using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PryBarreraSP3
{
    public partial class frmConsulta : Form
    {
        public frmConsulta()
        {
            InitializeComponent();
        }

        private void frmConsulta_Load(object sender, EventArgs e)
        {
            CargarMaquinas();
        }

        private void CargarMaquinas()
        {
            List<Maquina> lista = Database.ObtenerMaquinas();
            cmbMaquina.DataSource = null;
            cmbMaquina.DataSource = lista;
            cmbMaquina.DisplayMember = "ToString";
            cmbMaquina.ValueMember = "Id";

            dgvOrdenes.DataSource = null;
            lblTotalHoras.Text = "—";
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cmbMaquina.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná una máquina para consultar.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var maquina = (Maquina)cmbMaquina.SelectedItem;

                List<OrdenProduccion> lista = Database.ObtenerOrdenesPorMaquina(maquina.Id);
                dgvOrdenes.DataSource = null;
                dgvOrdenes.DataSource = lista;

                if (dgvOrdenes.Columns.Count > 0)
                {
                    dgvOrdenes.Columns["Id"].HeaderText = "ID";
                    dgvOrdenes.Columns["Id"].Width = 50;
                    dgvOrdenes.Columns["Descripcion"].HeaderText = "Descripción";
                    dgvOrdenes.Columns["MaquinaId"].Visible = false;
                    dgvOrdenes.Columns["NombreMaquina"].Visible = false;
                    dgvOrdenes.Columns["HorasTrabajo"].HeaderText = "Horas";
                    dgvOrdenes.Columns["HorasTrabajo"].Width = 80;
                }

                int totalHoras = Database.ObtenerTotalHorasPorMaquina(maquina.Id);
                lblTotalHoras.Text = totalHoras + " hs";

                if (lista.Count == 0)
                {
                    MessageBox.Show(
                        $"La máquina \"{maquina.Nombre}\" no tiene órdenes registradas.",
                        "Sin resultados",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

//comentario de prueba para subir al repositorio