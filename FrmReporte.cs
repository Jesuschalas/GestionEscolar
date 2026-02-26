using CapaDatos;
using CapaNegocio;
using Microsoft.Reporting.WinForms;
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
    public partial class FrmReporte : Form
    {
         private ReporteBL reporteBL = new ReporteBL();

        EstudianteBL estudianteBL = new EstudianteBL();

        ReporteBL bl = new ReporteBL();
        public FrmReporte()
        {
            InitializeComponent();
            
           
        }

        private void FrmReporte_Load(object sender, EventArgs e)
        {

            cboAreaTecnica.DataSource = AreaTecnicaBL.Listar();
            cboEstudiante.DataSource = estudianteBL.Listar();
            cboEstudiante.DisplayMember = "Nombre";
            cboEstudiante.ValueMember = "Id_Estudiante";

            cboAreaTecnica.DataSource = AreaTecnicaBL.Listar();
            cboAreaTecnica.DisplayMember = "Nombre_Area_Tecnica";
            cboAreaTecnica.ValueMember = "Id_Area_Tecnica";

          
        

        }

        

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            int idEstudiante = Convert.ToInt32(cboEstudiante.SelectedValue);
            int idArea = Convert.ToInt32(cboAreaTecnica.SelectedValue);

            string nombreEstudiante = cboEstudiante.Text;

            DataTable dt = reporteBL.ReporteEstudiante(idEstudiante, idArea);

            FrmReporteVista frm = new FrmReporteVista(dt, nombreEstudiante);
            frm.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int idEstudiante = Convert.ToInt32(cboEstudiante.SelectedValue);
            int idArea = Convert.ToInt32(cboAreaTecnica.SelectedValue);

            string nombreEstudiante = cboEstudiante.Text; // 🔥 AQUÍ TOMAMOS EL NOMBRE

            DataTable dt = reporteBL.ReporteEstudiante(idEstudiante, idArea);

            FrmReporteVista frm = new FrmReporteVista(dt, nombreEstudiante);
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
