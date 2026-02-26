using CapaDatos;
using CapaNegocio;
using CapaPresentacion;
using System;
using System.Drawing;
using System.Windows.Forms;


namespace Presentacion
{

    public partial class Form1 : Form
    {
        int idEstudianteSeleccionado = 0;


        public Form1()
        {
            InitializeComponent();

        }



        private void ConfigurarDataGridView()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
        }

        private void EstiloDataGridView()
        {
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.MidnightBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            EstiloDataGridView();
            CargarAreas();
            CargarEstudiantes();
        }

        // =========================
        // MÉTODOS
        // =========================
        private void CargarAreas()
        {
            cmbArea.DataSource = null;
            cmbArea.DataSource = AreaTecnicaBL.Listar();
            cmbArea.DisplayMember = "Nombre_Area_Tecnica";
            cmbArea.ValueMember = "id_Area_Tecnica";
            cmbArea.SelectedIndex = -1;
        }
        private void CargarEstudiantes()
        {
            dataGridView1.DataSource = EstudianteBL.ListarConArea();

            dataGridView1.Columns["id_Estudiante"].Visible = false;
            dataGridView1.Columns["id_Area_Tecnica"].Visible = false;

            dataGridView1.Columns["Nombre"].HeaderText = "Nombre";
            dataGridView1.Columns["Apellidos"].HeaderText = "Apellidos";
            dataGridView1.Columns["Direccion"].HeaderText = "Dirección";
            dataGridView1.Columns["Telefono"].HeaderText = "Teléfono";
            dataGridView1.Columns["Email"].HeaderText = "Email";
            dataGridView1.Columns["AreaTecnica"].HeaderText = "Área Técnica";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }



        private void Limpiar()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            cmbArea.SelectedIndex = -1;
            idEstudianteSeleccionado = 0;

        }





        // =========================
        // GUARDAR
        // =========================









        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

            idEstudianteSeleccionado = Convert.ToInt32(fila.Cells["id_Estudiante"].Value);

            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtApellidos.Text = fila.Cells["Apellidos"].Value.ToString();
            txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtEmail.Text = fila.Cells["Email"].Value.ToString();

            cmbArea.SelectedValue =
                Convert.ToInt32(fila.Cells["id_Area_Tecnica"].Value);

        }



     
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = EstudianteBL.Buscar(txtBuscar.Text.Trim());
        }


        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (salir == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("El apellido es obligatorio");
                txtApellidos.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("La dirección es obligatoria");
                txtDireccion.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono es obligatorio");
                txtTelefono.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("El email es obligatorio");
                txtEmail.Focus();
                return false;
            }

            if (cmbArea.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un área técnica");
                cmbArea.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            CapaDatos.Estudiante est = new CapaDatos.Estudiante
            {
                Nombre = txtNombre.Text,
                Apellidos = txtApellidos.Text,
                Direccion = txtDireccion.Text,
                Telefono = txtTelefono.Text,
                Email = txtEmail.Text,
                id_Area_Tecnica = Convert.ToInt32(cmbArea.SelectedValue)
            };

            if (idEstudianteSeleccionado == 0)
            {
                EstudianteBL.Guardar(est);
                MessageBox.Show("Estudiante registrado");
            }
            else
            {
                est.id_Estudiante = idEstudianteSeleccionado;
                EstudianteBL.Actualizar(est);
                MessageBox.Show("Estudiante actualizado");
            }

            CargarEstudiantes();
            Limpiar();

        }



        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idEstudianteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un estudiante");
                return;
            }

            EstudianteBL.Eliminar(idEstudianteSeleccionado);

            MessageBox.Show("Estudiante eliminado");

            CargarEstudiantes();
            Limpiar();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                FrmProfesor frm = new FrmProfesor();
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario: " + ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FrmProfesorMateria frm = new FrmProfesorMateria();
            frm.ShowDialog();
        }


    
        
        private void btnEstMat_Clik_1(object sender, EventArgs e)
        {
            FrmEstudianteMateria frm = new FrmEstudianteMateria();
            frm.ShowDialog();

        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            FrmReporte frm = new FrmReporte();
            frm.ShowDialog();
        }
    }
}

