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
    public partial class frmOrdenes : Form
    {
        public frmOrdenes()
        {
            InitializeComponent();
        }

        private void frmOrdenes_Load(object sender, EventArgs e)
        {
            CargarMaquinas();
            CargarGrilla();
        }

        private void CargarMaquinas()
        {
            List<Maquina> lista = Database.ObtenerMaquinas();
            cmbMaquina.DataSource = null;
            cmbMaquina.DataSource = lista;
            cmbMaquina.DisplayMember = "ToString";
            cmbMaquina.ValueMember = "Id";

            if (lista.Count == 0)
            {
                MessageBox.Show(
                    "No hay máquinas registradas. Registrá al menos una máquina antes de crear órdenes.",
                    "Sin máquinas",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarGrilla()
        {
            List<OrdenProduccion> lista = Database.ObtenerOrdenes();
            dgvOrdenes.DataSource = null;
            dgvOrdenes.DataSource = lista;

            if (dgvOrdenes.Columns.Count > 0)
            {
                dgvOrdenes.Columns["Id"].HeaderText = "ID";
                dgvOrdenes.Columns["Id"].Width = 50;
                dgvOrdenes.Columns["Descripcion"].HeaderText = "Descripción";
                dgvOrdenes.Columns["MaquinaId"].Visible = false;
                dgvOrdenes.Columns["NombreMaquina"].HeaderText = "Máquina";
                dgvOrdenes.Columns["HorasTrabajo"].HeaderText = "Horas";
                dgvOrdenes.Columns["HorasTrabajo"].Width = 80;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Ingresá la descripción de la orden.", "Dato faltante",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return;
            }

            if (cmbMaquina.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná una máquina.", "Dato faltante",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtHoras.Text, out int horas) || horas <= 0)
            {
                MessageBox.Show("Ingresá una cantidad de horas válida (número entero mayor a 0).", "Dato inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoras.Focus();
                return;
            }

            try
            {
                var maquina = (Maquina)cmbMaquina.SelectedItem;
                Database.InsertarOrden(txtDescripcion.Text.Trim(), maquina.Id, horas);
                MessageBox.Show("Orden registrada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpiar()
        {
            txtDescripcion.Clear();
            txtHoras.Clear();
            if (cmbMaquina.Items.Count > 0)
                cmbMaquina.SelectedIndex = 0;
            txtDescripcion.Focus();
        }
    }
}