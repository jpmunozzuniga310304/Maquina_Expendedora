using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace maquinaExpendedora_Ejercicio
{
    public partial class Form1 : Form
    {
        Operaciones op = new Operaciones(); // instancia de la clase operaciones
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Image imagen1 = Image.FromFile(@"Imagenes\hq720.jpg");
            bproducto1.Image = imagen1;
            bproducto1.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen2 = Image.FromFile(@"Imagenes\hq720.jpg");
            bproducto2.Image = imagen2;
            bproducto2.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen3 = Image.FromFile(@"Imagenes\hq720.jpg");
            bproducto3.Image = imagen3;
            bproducto3.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen4 = Image.FromFile(@"Imagenes\hq720.jpg");
            bproducto4.Image = imagen4;
            bproducto4.BackgroundImageLayout = ImageLayout.Stretch;

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bproducto1_Click(object sender, EventArgs e)
        {
        }

        private void button5_Click(object sender, EventArgs e)
        {
        }

        private void bproducto2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = Operaciones.comprarProducto(Tcodigo.Text, Tmonto.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Operaciones.Reporte());
        }

        private void ingresarProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Administracion admin = new Administracion(); // instancia de la ventana administracion
            admin.ShowDialog();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void bproducto3_Click(object sender, EventArgs e)
        {

        }

        private void bproducto4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }
    }
}
