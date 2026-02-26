using CapaDatos;
using CapaNegocio;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmProfesor : Form
    {
        private int idProfesor = 0;

        public FrmProfesor()
        {
            InitializeComponent();
        }

        private void FrmProfesor_Load(object sender, EventArgs e)
        {
            MostrarProfesor();
            CargarAreas();
        }
        ProfesorMateriaBL bl = new ProfesorMateriaBL();

        // ============================
        // MOSTRAR
        // ============================
        private void MostrarProfesor()
        {
            dgvProfesor.DataSource = ProfesorBL.Listar();
        }

        // ============================
        // CARGAR AREAS
        // ============================
        private void CargarAreas()
        {
            using (var context = new GestionEscolarEntities())
            {
                cmbArea.DataSource = context.Area_Tecnica.ToList();
                cmbArea.DisplayMember = "Nombre_Area_Tecnica";
                cmbArea.ValueMember = "id_Area_Tecnica";
                cmbArea.SelectedIndex = -1;
            }
        }
        
        

        // ============================
        // SELECCIONAR DEL GRID
        // ============================
        private void dgvProfesor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProfesor.Rows[e.RowIndex];

                idProfesor = Convert.ToInt32(fila.Cells["id_Profesor"].Value);
                txtNombre.Text = fila.Cells["Nombre_Profesor"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtEmail.Text = fila.Cells["Email"].Value.ToString();

                cmbArea.SelectedValue = fila.Cells["id_Area_Tecnica"].Value;
            }
        }


        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvProfesor.DataSource = ProfesorBL.Buscar(txtBuscar.Text.Trim());
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            cmbArea.SelectedIndex = -1;
            idProfesor = 0;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (cmbArea.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un área");
                return;
            }

            Profesor p = new Profesor()
            {
                Nombre_Profesor = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                id_Area_Tecnica = Convert.ToInt32(cmbArea.SelectedValue)
            };

            if (idProfesor == 0)
            {
                ProfesorBL.Guardar(p);
                MessageBox.Show("Profesor registrado correctamente");
            }
            else
            {
                p.id_Profesor = idProfesor;
                ProfesorBL.Actualizar(p);
                MessageBox.Show("Profesor actualizado correctamente");
                idProfesor = 0;
            }

            Limpiar();
            MostrarProfesor();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idProfesor != 0)
            {
                ProfesorBL.Eliminar(idProfesor);
                MessageBox.Show("Profesor eliminado correctamente");
                MostrarProfesor();
                Limpiar();
            }
            else
            {
                MessageBox.Show("Seleccione un profesor");
            }
    }

        private void btnSalir_Click(object sender, EventArgs e)
        {
       this.Close();
        }


    }
}

