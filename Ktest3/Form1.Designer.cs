namespace test3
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
            components = new System.ComponentModel.Container();
            textBox1 = new TextBox();
            btnGuardar = new Button();
            statusStrip1 = new StatusStrip();
            lblEstadoEdicion = new ToolStripStatusLabel();
            lblCursor = new ToolStripStatusLabel();
            pbGuardado = new ToolStripProgressBar();
            lblHoraSistema = new ToolStripStatusLabel();
            btnLimpiar = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            timer3 = new System.Windows.Forms.Timer(components);
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(10, 20);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(296, 128);
            textBox1.TabIndex = 0;
            textBox1.Click += textBox1_Actualizar;
            textBox1.TextChanged += textBox1_Actualizar;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(10, 170);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(82, 22);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblEstadoEdicion, lblCursor, pbGuardado, lblHoraSistema });
            statusStrip1.Location = new Point(0, 314);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 12, 0);
            statusStrip1.Size = new Size(700, 24);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblEstadoEdicion
            // 
            lblEstadoEdicion.Name = "lblEstadoEdicion";
            lblEstadoEdicion.Size = new Size(188, 19);
            lblEstadoEdicion.Spring = true;
            lblEstadoEdicion.Text = "Sin cambios";
            // 
            // lblCursor
            // 
            lblCursor.Name = "lblCursor";
            lblCursor.Size = new Size(188, 19);
            lblCursor.Spring = true;
            lblCursor.Text = "Pos: 0";
            // 
            // pbGuardado
            // 
            pbGuardado.Name = "pbGuardado";
            pbGuardado.Size = new Size(88, 18);
            // 
            // lblHoraSistema
            // 
            lblHoraSistema.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblHoraSistema.BorderStyle = Border3DStyle.Etched;
            lblHoraSistema.Name = "lblHoraSistema";
            lblHoraSistema.Size = new Size(188, 19);
            lblHoraSistema.Spring = true;
            lblHoraSistema.Text = "--:--:--";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(144, 170);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(82, 22);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // timer3
            // 
            timer3.Enabled = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btnLimpiar);
            Controls.Add(statusStrip1);
            Controls.Add(btnGuardar);
            Controls.Add(textBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnGuardar;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblEstadoEdicion;
        private ToolStripStatusLabel lblCursor;
        private ToolStripProgressBar pbGuardado;
        private Button btnLimpiar;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private ToolStripStatusLabel lblHoraSistema;
    }
}
