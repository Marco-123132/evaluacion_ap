using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using evaluacion_ap.Modelos;

namespace evaluacion_ap
{
    public partial class EditorialesFrm : Form
    {
        public EditorialesFrm()
        {
            InitializeComponent();
        }

        private void EditorialesFrm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Categoria.Obtener();
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }
        }
    }
   
}
