using System;
using System.Drawing;
using System.Windows.Forms;

namespace clasificacion_texturas
{
    public partial class Form1 : Form
    {
        private Bitmap imagenActual = null;
        private Clasificador clasificador = new Clasificador();

        public Form1()
        {
            InitializeComponent();
            CrearLeyenda();
        }

        // Crea la lista de colores con su tipo de superficie
        private void CrearLeyenda()
        {
            var leyenda = clasificador.ObtenerLeyenda();
            int x = 8;

            foreach (var item in leyenda)
            {
                // Cuadrado de color
                Panel colorBox = new Panel();
                colorBox.BackColor = item.Color;
                colorBox.Size = new Size(20, 20);
                colorBox.Location = new Point(x, 5);
                colorBox.BorderStyle = BorderStyle.FixedSingle;

                // Texto del tipo de superficie
                Label lbl = new Label();
                lbl.Text = item.Nombre;
                lbl.Location = new Point(x, 28);
                lbl.AutoSize = true;
                lbl.Font = new Font("Arial", 8F);

                pnlLeyenda.Controls.Add(colorBox);
                pnlLeyenda.Controls.Add(lbl);

                x += 95; // Espacio entre cada item
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagenActual?.Dispose();
                imagenActual = new Bitmap(ofd.FileName);
                picImagen.Image = new Bitmap(imagenActual);
                picMapa.Image = null;
                lblResultado.Text = "Resultado: Imagen cargada.";
                lblResultado.ForeColor = Color.Black;
                lblDetalle.Text = "Detalle: Presiona 'Clasificar y Generar Mapa'";
            }
        }

        private void btnClasificar_Click(object sender, EventArgs e)
        {
            if (imagenActual == null)
            {
                MessageBox.Show("Carga una imagen primero.");
                return;
            }

            string detalle;
            string resultado = clasificador.Clasificar(imagenActual, out detalle);

            lblResultado.Text = $"Resultado: {resultado}";
            lblResultado.ForeColor = resultado switch
            {
                "Césped" => Color.Green,
                "Tierra" => Color.SaddleBrown,
                "Cemento" => Color.Gray,
                "Asfalto" => Color.DarkSlateGray,
                _ => Color.Black
            };

            lblDetalle.Text = $"Detalle: {detalle}";

            Bitmap mapa = clasificador.GenerarMapa(imagenActual, tamanoCelda: 20);
            picMapa.Image = mapa;
        }
    }
}