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

namespace Presentacion
{
    public partial class FrmProfesorMateria : Form
    {
        int idProfesorMateria = 0;
        ProfesorMateriaBL bl = new ProfesorMateriaBL();

        public FrmProfesorMateria()
        {
            InitializeComponent();
        }
        private void CargarDatos()
        {
            dgvProfesorMateria.DataSource = bl.Listar();
         
            dgvProfesorMateria.Columns["Id_Profesor"].Visible = false;
            dgvProfesorMateria.Columns["Id_Materia"].Visible = false;
            dgvProfesorMateria.Columns["Id_Profesor_Materia"].Visible = false;


        }
        private void FrmProfesorMateria_Load(object sender, EventArgs e)
        {
            CargarDatos();
            CargarCombos();

            dgvProfesorMateria.EnableHeadersVisualStyles = false;

            dgvProfesorMateria.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkBlue;
            dgvProfesorMateria.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvProfesorMateria.DefaultCellStyle.BackColor = Color.White;
            dgvProfesorMateria.DefaultCellStyle.ForeColor = Color.Black;

            dgvProfesorMateria.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            dgvProfesorMateria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProfesorMateria.MultiSelect = false;

            dgvProfesorMateria.Columns["Profesor"].HeaderText = "Nombre del Profesor";
            dgvProfesorMateria.Columns["Materia"].HeaderText = "Nombre de la Materia";
            dgvProfesorMateria.ReadOnly = true;
            dgvProfesorMateria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProfesorMateria.MultiSelect = false;
            dgvProfesorMateria.AllowUserToAddRows = false;
            dgvProfesorMateria.AllowUserToDeleteRows = false;

        }


        private void dgvProfesorMateria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProfesorMateria.Rows[e.RowIndex];

                if (fila.Cells["Id_Profesor_Materia"]?.Value == null ||
        fila.Cells["Id_Profesor_Materia"].Value == DBNull.Value)
                    return;
            
                
            
                int idProfesor = Convert.ToInt32(fila.Cells["Id_Profesor"].Value);
                int idMateria = Convert.ToInt32(fila.Cells["Id_Materia"].Value);

                cboProfesor.SelectedValue = idProfesor;
                cboMateria.SelectedValue = idMateria;
                if (e.RowIndex < 0) return;

                var fil= dgvProfesorMateria.Rows[e.RowIndex];

                idProfesorMateria = Convert.ToInt32(fil.Cells["Id_Profesor_Materia"].Value);
                cboProfesor.SelectedValue = Convert.ToInt32(fil.Cells["Id_Profesor"].Value);
                cboMateria.SelectedValue = Convert.ToInt32(fil.Cells["Id_Materia"].Value);
            }
        }
        private bool ValidarCampos()
        {
            if (cboProfesor.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un profesor.");
                cboProfesor.Focus();
                return false;
            }

            if (cboMateria.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una materia.");
                cboMateria.Focus();
                return false;
            }

            return true;
        }
        private void LimpiarCampos()
        {
            idProfesorMateria = 0;
            cboProfesor.SelectedIndex = -1;
            cboMateria.SelectedIndex = -1;
        }

        

        private void CargarCombos()
        {
            // PROFESOREs
            cboProfesor.DataSource = bl.ListarProfesores();
            cboProfesor.DisplayMember = "Nombre_Profesor";
            cboProfesor.ValueMember = "Id_Profesor";
            cboProfesor.SelectedIndex = -1; // IMPORTANTE
        
        // MATERIAS
        cboMateria.DataSource = bl.ListarMaterias();
            cboMateria.DisplayMember = "Nombre_Materia";
            cboMateria.ValueMember = "Id_Materia";
            cboMateria.SelectedIndex = -1;
        }
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvProfesorMateria.DataSource = bl.Buscar(txtBuscar.Text);

            dgvProfesorMateria.Columns["Id_Profesor"].Visible = false;
            dgvProfesorMateria.Columns["Id_Materia"].Visible = false;
        }
        private void ActivarControles(bool estado)
        {
            cboProfesor.Enabled = estado;
            cboMateria.Enabled = estado;
            btnGuardar.Enabled = estado;
        }

      

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            int idProfesor = Convert.ToInt32(cboProfesor.SelectedValue);
            int idMateria = Convert.ToInt32(cboMateria.SelectedValue);

            bl.GuardarActualizar(idProfesorMateria, idProfesor, idMateria);

            if (idProfesorMateria == 0)
                MessageBox.Show("Registro guardado correctamente.");
            else
                MessageBox.Show("Registro actualizado correctamente.");

            CargarDatos();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            if (dgvProfesorMateria.CurrentRow != null)
            {
                int id = Convert.ToInt32(
                    dgvProfesorMateria.CurrentRow.Cells["Id_Profesor_Materia"].Value);

                bl.Eliminar(id);

                MessageBox.Show("Registro eliminado correctamente");

                CargarDatos();
            }
            else
            {
                MessageBox.Show("Seleccione un registro");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
