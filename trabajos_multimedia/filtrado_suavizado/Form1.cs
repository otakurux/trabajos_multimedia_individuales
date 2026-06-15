using System;
using System.Drawing;
using System.Windows.Forms;

namespace filtrado_suavizado
{
    public partial class Form1 : Form
    {
        private Bitmap imagenOriginal;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp|Todos los archivos|*.*";
                ofd.Title = "Seleccionar imagen";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Liberamos la imagen anterior si existe
                    imagenOriginal?.Dispose();

                    imagenOriginal = new Bitmap(ofd.FileName);
                    pictureBoxOriginal.Image = imagenOriginal;
                    pictureBoxResultado.Image = null;
                }
            }
        }

        private void btnSuavizar_Click(object sender, EventArgs e)
        {
            if (imagenOriginal == null)
            {
                MessageBox.Show("Primero debes cargar una imagen.", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                // Convertimos a 24bpp si es necesario (para PNG con transparencia, etc.)
                Bitmap fuente = ConvertirA24Bpp(imagenOriginal);

                // Aplicamos el filtro de promedio 3x3
                Bitmap resultado = MeanFilter.Apply(fuente);

                pictureBoxResultado.Image = resultado;

                if (fuente != imagenOriginal)
                    fuente.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al aplicar el filtro: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Convierte cualquier formato de píxel a Format24bppRgb para procesamiento uniforme.
        /// </summary>
        private Bitmap ConvertirA24Bpp(Bitmap entrada)
        {
            if (entrada.PixelFormat == System.Drawing.Imaging.PixelFormat.Format24bppRgb)
                return entrada;

            Bitmap salida = new Bitmap(entrada.Width, entrada.Height,
                System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(salida))
            {
                g.DrawImage(entrada, 0, 0);
            }

            return salida;
        }
    }
}