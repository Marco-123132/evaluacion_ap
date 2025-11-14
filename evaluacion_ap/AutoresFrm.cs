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
    public partial class AutoresFrm : Form
    {
        int autores_id = 0;
        public AutoresFrm()
        {
            InitializeComponent();
        }

        private void AutoresFrm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Autore.Obtener();
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }
        }

       

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombres = txtNombres.Text;
            string apellidos = txtApellidos.Text;
            string fecha_nacimiento = txtFecha.Text;
            string pais= txtPais.Text;
            string biografia = txtBiografia.Text;
            bool resultado = false;
            if (autores_id == 0)
            {
                resultado = Autore.Crear(nombres, apellidos, fecha_nacimiento, pais,biografia);
            }
            else
            {
                resultado = Autore.Editar(Autores_id, nombres, apellidos, fecha_nacimiento, pais,biografia);
            }

            if (resultado)
            {
                MessageBox.Show("Operacion Realizada Correctamente");
            }
            dgDatosView1.DataSource = Autore.Obtener();
            limpiar();
        }
    }
    }
}
