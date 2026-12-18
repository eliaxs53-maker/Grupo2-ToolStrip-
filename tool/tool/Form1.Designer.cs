namespace tool
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            tsbLimpiar = new ToolStripButton();
            tsbRojo = new ToolStripButton();
            textBox1 = new TextBox();
            menuStrip1 = new MenuStrip();
            miNuevo = new ToolStripMenuItem();
            miSalir = new ToolStripMenuItem();
            miVer = new ToolStripMenuItem();
            miAjuste = new ToolStripMenuItem();
            txtEditor = new TextBox();
            toolStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbLimpiar, tsbRojo });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbLimpiar
            // 
            tsbLimpiar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbLimpiar.Image = (Image)resources.GetObject("tsbLimpiar.Image");
            tsbLimpiar.ImageTransparentColor = Color.Magenta;
            tsbLimpiar.Name = "tsbLimpiar";
            tsbLimpiar.Size = new Size(51, 22);
            tsbLimpiar.Text = "Limpiar";
            tsbLimpiar.Click += tsbLimpiar_Click;
            // 
            // tsbRojo
            // 
            tsbRojo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbRojo.Image = (Image)resources.GetObject("tsbRojo.Image");
            tsbRojo.ImageTransparentColor = Color.Magenta;
            tsbRojo.Name = "tsbRojo";
            tsbRojo.Size = new Size(67, 22);
            tsbRojo.Text = "Color Rojo";
            tsbRojo.Click += tsbRojo_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 52);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(753, 56);
            textBox1.TabIndex = 1;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { miNuevo, miSalir, miVer });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 4;
            // 
            // miNuevo
            // 
            miNuevo.Name = "miNuevo";
            miNuevo.Size = new Size(54, 20);
            miNuevo.Text = "Nuevo";
            miNuevo.Click += miNuevo_Click;
            // 
            // miSalir
            // 
            miSalir.Name = "miSalir";
            miSalir.Size = new Size(41, 20);
            miSalir.Text = "Salir";
            miSalir.Click += miSalir_Click;
            // 
            // miVer
            // 
            miVer.Name = "miVer";
            miVer.Size = new Size(35, 20);
            miVer.Text = "Ver";
            miVer.Click += miVer_Click;
            // 
            // miAjuste
            // 
            miAjuste.CheckOnClick = true;
            miAjuste.Name = "miAjuste";
            miAjuste.Size = new Size(35, 20);
            miAjuste.Text = "Ver";
            // 
            // txtEditor
            // 
            txtEditor.Location = new Point(12, 114);
            txtEditor.Multiline = true;
            txtEditor.Name = "txtEditor";
            txtEditor.Size = new Size(753, 52);
            txtEditor.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtEditor);
            Controls.Add(textBox1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton tsbLimpiar;
        private ToolStripButton tsbRojo;
        private TextBox textBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem nuevoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private TextBox txtEditor;
        private ToolStripMenuItem miAjuste;
        private ToolStripMenuItem miNuevo;
        private ToolStripMenuItem miSalir;
        private ToolStripMenuItem miVer;
    }
}
