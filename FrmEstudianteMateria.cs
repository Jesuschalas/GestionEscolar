using CapaDatos;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CapaNegocio.EstudianteBL;

namespace Presentacion
{
    public partial class FrmEstudianteMateria : Form
    {
        CD_EstudianteMateria bl = new CD_EstudianteMateria();
        int idSeleccionado = 0;

        public FrmEstudianteMateria()
        {
            InitializeComponent();
        }
        private void FrmEstudianteMateria_Load(object sender, EventArgs e)

        {
            CargarDatos();
            CargarCombos();
            ConfigurarGrid();
            dgvEstudianteMateria.Columns["IdEstudianteMateria"].Visible = false;
            dgvEstudianteMateria.Columns["Id_Materia"].Visible = false;
            dgvEstudianteMateria.Columns["Id_Estudiante"].Visible = false;
        }
        void CargarDatos()
        {
            dgvEstudianteMateria.DataSource = bl.Listar();
        }
        private void dgvEstudianteMateria_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ConfigurarGrid()
        {
            dgvEstudianteMateria.ReadOnly = true;
            dgvEstudianteMateria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudianteMateria.MultiSelect = false;
            dgvEstudianteMateria.AllowUserToAddRows = false;

            dgvEstudianteMateria.BackgroundColor = Color.LightBlue;

            dgvEstudianteMateria.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkBlue;
            dgvEstudianteMateria.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEstudianteMateria.EnableHeadersVisualStyles = false;
        }



       
        
        void CargarCombos()
        {
            cboEstudiante.DataSource = bl.ListarEstudiantes();
            cboEstudiante.DisplayMember = "Nombre";
            cboEstudiante.ValueMember = "Id_Estudiante";

            cboMateria.DataSource = bl.ListarMaterias();
            cboMateria.DisplayMember = "Nombre_Materia";
            cboMateria.ValueMember = "Id_Materia";
        }

        private void dgvEstudianteMateria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEstudianteMateria.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells["IdEstudianteMateria"].Value);

                cboEstudiante.Text = fila.Cells["Estudiante"].Value.ToString();
                cboMateria.Text = fila.Cells["Materia"].Value.ToString();
            }
        }


        

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            bl.GuardarActualizar(
    idSeleccionado,
    Convert.ToInt32(cboEstudiante.SelectedValue),
    Convert.ToInt32(cboMateria.SelectedValue)
);

            MessageBox.Show("Guardado correctamente");

            idSeleccionado = 0;
            CargarDatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEstudianteMateria.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvEstudianteMateria.CurrentRow.Cells["IdEstudianteMateria"].Value);

                DialogResult result = MessageBox.Show(
                    "¿Seguro que deseas eliminar este registro?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bl.Eliminar(id);
                    MessageBox.Show("Registro eliminado correctamente");

                    CargarDatos();
                    idSeleccionado = 0;
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
