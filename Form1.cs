using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class Form1 : Form
    {
        private GrafoCiudad grafo;
        private List<string> rutaActiva = new List<string>();
        private FormResultados ventanaResultados = new FormResultados("Resultados", "");

        // Coordenadas compactas y optimizadas para que los 20 nodos queden totalmente visibles
        private Dictionary<string, Point> coordenadasMapa = new Dictionary<string, Point>        {
            { "Casa Rodríguez", new Point(90, 70) },
            { "Casa Pérez", new Point(250, 70) },
            { "Casa Morales", new Point(410, 70) },
            { "Casa Herrera", new Point(580, 70) },
            { "Casa López 1", new Point(90, 170) },
            { "Casa López 2", new Point(250, 170) },
            { "Casa López 3", new Point(410, 170) },
            { "Casa Jiménez", new Point(580, 170) },
            { "Parque Norte", new Point(90, 270) },
            { "Parque Sur", new Point(250, 270) },
            { "Parque Central", new Point(410, 270) },
            { "Parque Este", new Point(580, 270) },
            { "Universidad UPI", new Point(90, 370) },
            { "Universidad UNA", new Point(250, 370) },
            { "Clínica 1", new Point(410, 370) },
            { "Clínica 2", new Point(580, 370) },
            { "Iglesia", new Point(170, 490) },
            { "Centro Comercial Este", new Point(330, 490) },
            { "Centro Comercial Sur", new Point(490, 490) },
            { "Centro Comercial Oeste", new Point(650, 490) }
        };

        public Form1()
        {
            InitializeComponent();

            // Maximiza la ventana automáticamente al iniciar
            this.WindowState = FormWindowState.Maximized;

            grafo = new GrafoCiudad();

            // Evita parpadeos en el renderizado del mapa
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panelMapa, new object[] { true });

            CargarCombos();
            panelMapa.Refresh();
        }

        private void CargarCombos()
        {
            cmbOrigen.Items.Clear();
            cmbDestino.Items.Clear();

            foreach (var nombre in grafo.NombreAIndice.Keys)
            {
                cmbOrigen.Items.Add(nombre);
                cmbDestino.Items.Add(nombre);
            }

            if (cmbOrigen.Items.Count > 0) cmbOrigen.SelectedIndex = 0;
            if (cmbDestino.Items.Count > 12) cmbDestino.SelectedIndex = 12;
        }

        private void btnDijkstra_Click(object? sender, EventArgs e)
        {
            string origen = cmbOrigen.SelectedItem?.ToString() ?? "";
            string destino = cmbDestino.SelectedItem?.ToString() ?? "";
            if (!string.IsNullOrEmpty(origen) && !string.IsNullOrEmpty(destino))
            {
                var res = grafo.Dijkstra(origen, destino);
                rutaActiva = res.rutaNodos;
                panelMapa.Invalidate();

                txtResultados.Text = res.texto;

            }
        }

        private void btnFloyd_Click(object? sender, EventArgs e)
        {
            txtResultados.Text = grafo.Floyd();
        }

        private void btnWarshall_Click(object? sender, EventArgs e)
        {
            txtResultados.Text = grafo.Warshall();
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            rutaActiva.Clear();
            panelMapa.Invalidate();
            txtResultados.Clear();
            ventanaResultados.ActualizarContenido("Resultados", "");
        }

        private void PanelMapa_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Dibujar calles y pesos
            for (int i = 0; i < grafo.Nodos; i++)
            {
                for (int j = i + 1; j < grafo.Nodos; j++)
                {
                    int peso = grafo.Matriz[i, j];
                    if (peso > 0)
                    {
                        string n1 = grafo.IndiceANombre[i];
                        string n2 = grafo.IndiceANombre[j];
                        Point p1 = coordenadasMapa[n1];
                        Point p2 = coordenadasMapa[n2];

                        // Calle: borde beige y centro blanco, con puntas redondeadas
                        using (Pen penBorde = new Pen(Color.FromArgb(222, 213, 195), 14))
                        {
                            penBorde.StartCap = LineCap.Round;
                            penBorde.EndCap = LineCap.Round;
                            g.DrawLine(penBorde, p1, p2);
                        }
                        using (Pen penCalle = new Pen(Color.White, 9))
                        {
                            penCalle.StartCap = LineCap.Round;
                            penCalle.EndCap = LineCap.Round;
                            g.DrawLine(penCalle, p1, p2);
                        }

                        // Peso dentro de un círculo blanco
                        int midX = (p1.X + p2.X) / 2;
                        int midY = (p1.Y + p2.Y) / 2;
                        g.FillEllipse(Brushes.White, midX - 10, midY - 10, 20, 20);
                        using (Pen penPeso = new Pen(Color.FromArgb(200, 190, 170), 1.5f))
                            g.DrawEllipse(penPeso, midX - 10, midY - 10, 20, 20);
                        using (var fuentePeso = new Font("Segoe UI", 8, FontStyle.Bold))
                        using (var formato = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString(peso.ToString(), fuentePeso, Brushes.DimGray, new RectangleF(midX - 10, midY - 10, 20, 20), formato);
                    }
                }
            }

            // 2. Dibujar ruta óptima en rojo si existe
                       using (Pen penRuta = new Pen(Color.Crimson, 6))
            using (Pen brillo = new Pen(Color.FromArgb(70, Color.Crimson), 16))
            {
                penRuta.StartCap = LineCap.Round;
                penRuta.EndCap = LineCap.Round;
                brillo.StartCap = LineCap.Round;
                brillo.EndCap = LineCap.Round;

                for (int i = 0; i < rutaActiva.Count - 1; i++)
                {
                    Point p1 = coordenadasMapa[rutaActiva[i]];
                    Point p2 = coordenadasMapa[rutaActiva[i + 1]];
                    g.DrawLine(brillo, p1, p2);
                    g.DrawLine(penRuta, p1, p2);
                }
            }
       

            // 3. Dibujar nodos y nombres
            foreach (var nodo in coordenadasMapa)
            {
                Point pt = nodo.Value;
                Rectangle rect = new Rectangle(pt.X - 12, pt.Y - 12, 24, 24);

                bool enRuta = rutaActiva.Contains(nodo.Key);
                Brush b = enRuta ? Brushes.Crimson : Brushes.RoyalBlue;

                DibujarLugar(g, nodo.Key, pt);

                g.DrawString(nodo.Key, new Font("Segoe UI", 8f, FontStyle.Bold), Brushes.Black, pt.X - 35, pt.Y + 14);
            }
        }


                    private void DibujarLugar(Graphics g, string nombre, Point pt)
        {
            int x = pt.X - 20;
            int y = pt.Y - 20;

            if (nombre.StartsWith("Parque"))
            {
                // Árbol: tronco y copa
                g.FillRectangle(Brushes.SaddleBrown, x + 17, y + 26, 6, 14);
                Point[] copa = { new Point(x + 20, y), new Point(x + 4, y + 30), new Point(x + 36, y + 30) };
                g.FillPolygon(Brushes.ForestGreen, copa);
                g.DrawPolygon(Pens.Black, copa);
            }
            else if (nombre.StartsWith("Universidad"))
            {
                // Edificio azul con ventanas
                g.FillRectangle(Brushes.SteelBlue, x, y + 6, 40, 34);
                g.DrawRectangle(Pens.Black, x, y + 6, 40, 34);
                for (int fila = 0; fila < 2; fila++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        g.FillRectangle(Brushes.LightCyan, x + 5 + col * 12, y + 11 + fila * 12, 7, 7);
                    }
                }
            }
            else if (nombre.StartsWith("Centro Comercial"))
            {
                // Edificio naranja con ventanas
                g.FillRectangle(Brushes.Orange, x, y + 6, 40, 34);
                g.DrawRectangle(Pens.Black, x, y + 6, 40, 34);
                for (int fila = 0; fila < 2; fila++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        g.FillRectangle(Brushes.SaddleBrown, x + 5 + col * 12, y + 11 + fila * 12, 7, 7);
                    }
                }
            }
            else
            {
                // Casa, clínica o iglesia: pared, techo y puerta
                Brush pared = Brushes.Tomato;
                if (nombre.StartsWith("Clínica")) pared = Brushes.Pink;
                if (nombre.StartsWith("Iglesia")) pared = Brushes.MediumPurple;

                g.FillRectangle(pared, x + 5, y + 18, 30, 22);
                g.DrawRectangle(Pens.Black, x + 5, y + 18, 30, 22);

                Point[] techo = { new Point(x, y + 20), new Point(x + 20, y + 2), new Point(x + 40, y + 20) };
                g.FillPolygon(Brushes.DarkRed, techo);
                g.DrawPolygon(Pens.Black, techo);

                g.FillRectangle(Brushes.SandyBrown, x + 16, y + 28, 8, 12);
            }
        }

        private void MostrarResultados(string titulo, string texto)
        {
            ventanaResultados.ActualizarContenido(titulo, texto);
            if (!ventanaResultados.Visible)
            {
                ventanaResultados.Show(this);
            }
            ventanaResultados.BringToFront();
        }

        private void cmbOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
