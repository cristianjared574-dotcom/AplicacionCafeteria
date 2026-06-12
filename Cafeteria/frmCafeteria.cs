using prySistema_Cafeteria_Bebidas.cafeteria;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace AplicacionCafeteria.Cafeteria
{
    public partial class frmCafeteria : Form
    {
        private List<Bebidas> bebidas;
        public frmCafeteria()
        {
            InitializeComponent();
            bebidas = new List<Bebidas>();
        }

        private void rdbCaliente_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCaliente.Checked)
            {
                lblExtra.Text = "Temperatura";
                cmbTipoEnvase.Visible = false;
                lblEnvase.Visible = false;
            }
        }
        private void rdbRefrescante_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbRefrescante.Checked)
            {
                lblExtra.Text = "Cantidad de gramos de Azúcar";
                cmbTipoEnvase.Visible = true;
                lblEnvase.Visible = true;
            }
        }

        private void rdbFrio_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbFrio.Checked)
            { 
                lblExtra.Text = "Hielos";
                cmbTipoEnvase.Visible = false;
                lblEnvase.Visible = false;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //recatamos valores
            string nombre = txtNombre.Text.Trim();
            string tamano = cmbTamano.Text.Trim();
            float precio= float.Parse(txtPrecio.Text.Trim());
            int extra=int.Parse(txtExtra.Text.Trim());

            if (rdbCaliente.Checked)
            {
                bebidas.Add(new BebidaCaliente(nombre,tamano,precio,extra));
            }
            else if (rdbRefrescante.Checked)
            {
                string tipoEnvase = cmbTipoEnvase.Text.Trim();
                bebidas.Add(new BebidaRefrescante(nombre,tamano,precio,extra,tipoEnvase));
            }
            else
            {
                bebidas.Add(new BebidaFria(nombre,tamano,precio,extra));
            }

            if (bebidas[bebidas.Count-1] is BebidaFria fria)
            {
                lsbBebidas.Items.Add(fria.MostrarDescripcion());

            }else if (bebidas[bebidas.Count-1] is BebidaCaliente caliente)
            {
                lsbBebidas.Items.Add(caliente.MostrarDescripcion());
            }
            else if (bebidas[bebidas.Count-1] is BebidaRefrescante refrescante)
            {
                lsbBebidas.Items.Add(refrescante.MostrarDescripcion());
            }

            //lsbBebidas.Items.Add(bebidas[bebidas.Count-1].);

            lblCantidad.Text = bebidas.Count + " Bebidas Registradas";
            Limpiarcomponentes();
        }

        private void Limpiarcomponentes()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtExtra.Clear();
            cmbTamano.SelectedIndex = -1;
        }

        private void lsbBebidas_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblDescripcion.Text = bebidas[lsbBebidas.SelectedIndex].preparar();
        }

        
    }
}
