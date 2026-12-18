using System;
using System.Drawing;
using System.Windows.Forms;
namespace tool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarToolStrip();
        }

        //Ejercicio de ejemplo en la clase
        private void ConfigurarToolStrip()
        {
            ToolStrip barra = new ToolStrip();

            ToolStripButton btnRojo = new ToolStripButton("Fondo Rojo");
            ToolStripButton btnVerde = new ToolStripButton("Fondo Verde");
            ToolStripSeparator separador = new ToolStripSeparator();
            ToolStripButton btnLimpiar = new ToolStripButton("Restaurar");

            btnRojo.Click += (s, e) => this.BackColor = Color.MistyRose;
            btnVerde.Click += (s, e) => this.BackColor = Color.Honeydew;
            btnLimpiar.Click += (s, e) => this.BackColor = SystemColors.Control;

            barra.Items.AddRange(new ToolStripItem[] { btnRojo, btnVerde, separador, btnLimpiar });
            this.Controls.Add(barra);
        }

        //Ejercicio práctico toolstrip
        private void tsbLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void tsbRojo_Click(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Red;
        }

        //Ejercicio práctico menustrip

        private void Form1_Load(object sender, EventArgs e)
        {
            miNuevo.ShortcutKeys = Keys.Control | Keys.N;
        }

        private void miNuevo_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
        }

        private void miSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void miVer_Click(object sender, EventArgs e)
        {
            txtEditor.WordWrap = miVer.Checked;

        }
    }
}
