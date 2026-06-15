using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient; // Requiere el paquete NuGet 'Microsoft.Data.SqlClient'
using System.Drawing;
using System.Linq;

namespace clasificacion_texturas
{
    public class Clasificador
    {
        // Cadena de conexión: modifica el servidor según el tuyo
        private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=ClasificadorDB;User Id=sa;Password=NIC64265ol@;TrustServerCertificate=True;";

        private List<Firma> firmas;

        public Clasificador()
        {
            CargarFirmasDesdeBD();
        }

        // Carga las firmas desde SQL Server
        private void CargarFirmasDesdeBD()
        {
            firmas = new List<Firma>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Nombre, R, G, B, Textura, ColorA, ColorR, ColorG, ColorB FROM FirmasEspectrales";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            firmas.Add(new Firma(
                                reader["Nombre"].ToString(),
                                Convert.ToDouble(reader["R"]),
                                Convert.ToDouble(reader["G"]),
                                Convert.ToDouble(reader["B"]),
                                Convert.ToDouble(reader["Textura"]),
                                Color.FromArgb(
                                    Convert.ToInt32(reader["ColorA"]),
                                    Convert.ToInt32(reader["ColorR"]),
                                    Convert.ToInt32(reader["ColorG"]),
                                    Convert.ToInt32(reader["ColorB"])
                                )
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar firmas desde la base de datos: " + ex.Message);
            }
        }

        // Devuelve la lista para la leyenda
        public (string Nombre, Color Color)[] ObtenerLeyenda()
        {
            return firmas.Select(f => (f.Nombre, f.ColorMapa)).ToArray();
        }

        // Clasificación global
        public string Clasificar(Bitmap bmp, out string detalle)
        {
            double r, g, b, textura;
            AnalizarRegion(bmp, 0, 0, bmp.Width, bmp.Height, out r, out g, out b, out textura);

            string resultado = ClasificarPorValores(r, g, b, textura, out double confianza);

            detalle = $"RGB({r:0},{g:0},{b:0}) | Textura:{textura:0.0} | Confianza:{confianza:0}%";
            return resultado;
        }

        // Genera el mapa temático
        public Bitmap GenerarMapa(Bitmap original, int tamanoCelda)
        {
            Bitmap mapa = new Bitmap(original.Width, original.Height);

            using (Graphics g = Graphics.FromImage(mapa))
            {
                g.DrawImage(original, 0, 0, original.Width, original.Height);

                for (int y = 0; y < original.Height; y += tamanoCelda)
                {
                    for (int x = 0; x < original.Width; x += tamanoCelda)
                    {
                        int w = Math.Min(tamanoCelda, original.Width - x);
                        int h = Math.Min(tamanoCelda, original.Height - y);

                        double r, gVal, bVal, textura;
                        AnalizarRegion(original, x, y, w, h, out r, out gVal, out bVal, out textura);

                        string tipo = ClasificarPorValores(r, gVal, bVal, textura, out _);
                        Color colorMapa = firmas.First(f => f.Nombre == tipo).ColorMapa;

                        using (Brush brocha = new SolidBrush(colorMapa))
                        {
                            g.FillRectangle(brocha, x, y, w, h);
                        }

                        using (Pen pluma = new Pen(Color.FromArgb(60, 0, 0, 0), 1))
                        {
                            g.DrawRectangle(pluma, x, y, w - 1, h - 1);
                        }
                    }
                }
            }

            return mapa;
        }

        private void AnalizarRegion(Bitmap bmp, int x, int y, int w, int h,
            out double r, out double g, out double b, out double textura)
        {
            double sumR = 0, sumG = 0, sumB = 0;
            int total = w * h;
            double[] luminosidades = new double[total];
            int idx = 0;

            for (int yy = 0; yy < h; yy++)
            {
                for (int xx = 0; xx < w; xx++)
                {
                    Color c = bmp.GetPixel(x + xx, y + yy);
                    sumR += c.R;
                    sumG += c.G;
                    sumB += c.B;
                    luminosidades[idx++] = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
                }
            }

            r = sumR / total;
            g = sumG / total;
            b = sumB / total;

            double mediaLum = luminosidades.Average();
            textura = Math.Sqrt(luminosidades.Select(l => Math.Pow(l - mediaLum, 2)).Average());
        }

        private string ClasificarPorValores(double r, double g, double b, double textura, out double confianza)
        {
            if (firmas.Count == 0)
            {
                confianza = 0;
                return "Sin firmas";
            }

            double mejorDist = double.MaxValue;
            Firma mejorFirma = firmas[0];

            foreach (var firma in firmas)
            {
                double dColor = Math.Sqrt(Math.Pow(r - firma.R, 2) + Math.Pow(g - firma.G, 2) + Math.Pow(b - firma.B, 2));
                double dTextura = Math.Abs(textura - firma.Textura);
                double distancia = (dColor * 0.7) + (dTextura * 3.0);

                if (distancia < mejorDist)
                {
                    mejorDist = distancia;
                    mejorFirma = firma;
                }
            }

            confianza = Math.Max(0, 100 - (mejorDist / 3.0));
            return mejorFirma.Nombre;
        }

        private class Firma
        {
            public string Nombre;
            public double R, G, B, Textura;
            public Color ColorMapa;

            public Firma(string n, double r, double g, double b, double t, Color color)
            {
                Nombre = n; R = r; G = g; B = b; Textura = t; ColorMapa = color;
            }
        }
    }
}