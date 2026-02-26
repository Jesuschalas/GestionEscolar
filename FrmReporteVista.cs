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
    public partial class FrmReporteVista : Form
    {

        private DataTable dt;
        private string nombreEstudiante;
        public FrmReporteVista(DataTable datos, string nombre)
        {
            InitializeComponent();
            dt = datos;
            nombreEstudiante = nombre;

        }

        private void FrmReporteVista_Load(object sender, EventArgs e)
        {

           
            reportViewer1.LocalReport.ReportPath = "Repopopo.rdlc";

            ReportDataSource rds = new ReportDataSource("DataSet1", dt);

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);

            ReportParameter param = new ReportParameter("pEstudiante", nombreEstudiante);
            reportViewer1.LocalReport.SetParameters(param);

            reportViewer1.RefreshReport();
        }

      
    }
}
