namespace clasificacion_texturas
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            picImagen = new PictureBox();
            picMapa = new PictureBox();
            btnCargar = new Button();
            btnClasificar = new Button();
            lblResultado = new Label();
            lblDetalle = new Label();
            label1 = new Label();
            label2 = new Label();
            pnlLeyenda = new Panel();
            lblTituloLeyenda = new Label();
            ((System.ComponentModel.ISupportInitialize)picImagen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMapa).BeginInit();
            SuspendLayout();

            // picImagen - Imagen Original
            picImagen.BorderStyle = BorderStyle.FixedSingle;
            picImagen.Location = new Point(20, 40);
            picImagen.Name = "picImagen";
            picImagen.Size = new Size(400, 300);
            picImagen.SizeMode = PictureBoxSizeMode.Zoom;
            picImagen.TabIndex = 0;
            picImagen.TabStop = false;

            // picMapa - Mapa de Superficies
            picMapa.BorderStyle = BorderStyle.FixedSingle;
            picMapa.Location = new Point(440, 40);
            picMapa.Name = "picMapa";
            picMapa.Size = new Size(400, 300);
            picMapa.SizeMode = PictureBoxSizeMode.Zoom;
            picMapa.TabIndex = 1;
            picMapa.TabStop = false;

            // label1 - Título Original
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(120, 19);
            label1.TabIndex = 2;
            label1.Text = "Imagen Original";

            // label2 - Título Mapa
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(440, 20);
            label2.Name = "label2";
            label2.Size = new Size(170, 19);
            label2.TabIndex = 3;
            label2.Text = "Mapa de Superficies";

            // btnCargar
            btnCargar.Location = new Point(20, 360);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(170, 40);
            btnCargar.TabIndex = 4;
            btnCargar.Text = "Cargar Imagen";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;

            // btnClasificar
            btnClasificar.Location = new Point(210, 360);
            btnClasificar.Name = "btnClasificar";
            btnClasificar.Size = new Size(210, 40);
            btnClasificar.TabIndex = 5;
            btnClasificar.Text = "Clasificar y Generar Mapa";
            btnClasificar.UseVisualStyleBackColor = true;
            btnClasificar.Click += btnClasificar_Click;

            // pnlLeyenda - Panel para la lista de colores
            pnlLeyenda.BorderStyle = BorderStyle.FixedSingle;
            pnlLeyenda.Location = new Point(440, 355);
            pnlLeyenda.Name = "pnlLeyenda";
            pnlLeyenda.Size = new Size(400, 50);
            pnlLeyenda.TabIndex = 6;

            // lblTituloLeyenda
            lblTituloLeyenda.AutoSize = true;
            lblTituloLeyenda.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblTituloLeyenda.Location = new Point(440, 340);
            lblTituloLeyenda.Name = "lblTituloLeyenda";
            lblTituloLeyenda.Size = new Size(70, 18);
            lblTituloLeyenda.TabIndex = 7;
            lblTituloLeyenda.Text = "Leyenda:";

            // lblResultado
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Arial", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblResultado.Location = new Point(20, 420);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(140, 27);
            lblResultado.TabIndex = 8;
            lblResultado.Text = "Resultado:";

            // lblDetalle
            lblDetalle.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblDetalle.Location = new Point(20, 460);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(820, 50);
            lblDetalle.TabIndex = 9;
            lblDetalle.Text = "Detalle:";

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(870, 530);
            Controls.Add(lblTituloLeyenda);
            Controls.Add(pnlLeyenda);
            Controls.Add(lblDetalle);
            Controls.Add(lblResultado);
            Controls.Add(btnClasificar);
            Controls.Add(btnCargar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(picMapa);
            Controls.Add(picImagen);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clasificador de Superficies - Mapa Temático";
            ((System.ComponentModel.ISupportInitialize)picImagen).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMapa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picImagen;
        private PictureBox picMapa;
        private Button btnCargar;
        private Button btnClasificar;
        private Label lblResultado;
        private Label lblDetalle;
        private Label label1;
        private Label label2;
        private Panel pnlLeyenda;
        private Label lblTituloLeyenda;
    }
}