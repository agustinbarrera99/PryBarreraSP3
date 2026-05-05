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
    public partial class frmMaquinas : Form
    {
        public frmMaquinas()
        {
            InitializeComponent();
        }

        private void frmMaquinas_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            List<Maquina> lista = Database.ObtenerMaquinas();
            dgvMaquinas.DataSource = null;
            dgvMaquinas.DataSource = lista;

            if (dgvMaquinas.Columns.Count > 0)
            {
                dgvMaquinas.Columns["Id"].HeaderText = "ID";
                dgvMaquinas.Columns["Id"].Width = 50;
                dgvMaquinas.Columns["Nombre"].HeaderText = "Nombre";
                dgvMaquinas.Columns["CapacidadInyeccion"].HeaderText = "Capacidad (m³/h)";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingresá el nombre de la máquina.", "Dato faltante",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (!int.TryParse(txtCapacidad.Text, out int capacidad) || capacidad <= 0)
            {
                MessageBox.Show("Ingresá una capacidad válida (número entero mayor a 0).", "Dato inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCapacidad.Focus();
                return;
            }

            try
            {
                Database.InsertarMaquina(txtNombre.Text.Trim(), capacidad);
                MessageBox.Show("Máquina registrada correctamente.", "Éxito",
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMaquinas.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná una máquina de la lista.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var maquina = (Maquina)dgvMaquinas.CurrentRow.DataBoundItem;

            var confirmar = MessageBox.Show(
                $"¿Eliminar la máquina \"{maquina.Nombre}\"?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            try
            {
                bool eliminado = Database.EliminarMaquina(maquina.Id);
                if (!eliminado)
                {
                    MessageBox.Show(
                        "No se puede eliminar la máquina porque tiene órdenes de producción asociadas.",
                        "Operación no permitida",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Máquina eliminada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtCapacidad.Clear();
            txtNombre.Focus();
        }
    }
}