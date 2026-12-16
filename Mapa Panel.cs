using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public class MapaPanel : Panel
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> RutaActiva { get; set; } = new List<string>();

        private readonly Dictionary<string, Point> coordenadasMapa = new Dictionary<string, Point>
        {
            { "Casa Rodríguez", new Point(80, 60) },
            { "Casa Pérez", new Point(220, 60) },
            { "Casa Morales", new Point(380, 60) },
            { "Casa Herrera", new Point(560, 60) },
            { "Casa López 1", new Point(80, 160) },
            { "Casa López 2", new Point(220, 160) },
            { "Casa López 3", new Point(380, 160) },
            { "Casa Jiménez", new Point(560, 160) },
            { "Parque Norte", new Point(80, 260) },
            { "Parque Sur", new Point(220, 260) },
            { "Parque Central", new Point(380, 260) },
            { "Parque Este", new Point(560, 260) },
            { "Universidad UPI", new Point(80, 360) },
            { "Universidad UNA", new Point(220, 360) },
            { "Clínica 1", new Point(380, 360) },
            { "Clínica 2", new Point(560, 360) },
            { "Iglesia", new Point(140, 460) },
            { "Centro Comercial Este", new Point(290, 460) },
            { "Centro Comercial Sur", new Point(450, 460) },
            { "Centro Comercial Oeste", new Point(620, 460) }
        };

        public MapaPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            this.BackColor = Color.FromArgb(245, 247, 250);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (var nodo in coordenadasMapa)
            {
                Point pt = nodo.Value;
                Rectangle rect = new Rectangle(pt.X - 12, pt.Y - 12, 24, 24);

                bool enRuta = RutaActiva != null && RutaActiva.Contains(nodo.Key);
                Brush b = enRuta ? Brushes.Crimson : Brushes.RoyalBlue;

                g.FillEllipse(b, rect);
                g.DrawEllipse(Pens.Black, rect);
                g.DrawString(nodo.Key, new Font("Segoe UI", 8f, FontStyle.Bold), Brushes.Black, pt.X - 35, pt.Y + 14);
            }
        }
    }
}