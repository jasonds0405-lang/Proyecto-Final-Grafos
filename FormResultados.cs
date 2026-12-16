using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class FormResultados : Form
    {
        private TextBox txtDetalle = null!;

        public FormResultados(string titulo, string contenido)
        {
            InitializeComponentConfig(titulo, contenido);
        }

        private void InitializeComponentConfig(string titulo, string contenido)
        {
            this.Text = titulo;
            this.Size = new Size(650, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;

            // Evitar que al cerrar la ventana se destruya el objeto por completo, 
            // permitiendo ocultarla y reutilizarla si se prefiere, o simplemente dejar que se recree.
            this.FormClosing += (s, e) => {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true; // Oculta en lugar de destruir para reutilizar la misma instancia
                    this.Hide();
                }
            };

            txtDetalle = new TextBox();
            txtDetalle.Multiline = true;
            txtDetalle.ReadOnly = true;
            txtDetalle.ScrollBars = ScrollBars.Vertical;
            txtDetalle.BackColor = Color.FromArgb(30, 41, 59);
            txtDetalle.ForeColor = Color.White;
            txtDetalle.Font = new Font("Consolas", 10F);
            txtDetalle.Dock = DockStyle.Fill;
            txtDetalle.Text = contenido;

            this.Controls.Add(txtDetalle);
        }

        // Método clave para actualizar texto y título al instante
        public void ActualizarContenido(string nuevoTitulo, string nuevoContenido)
        {
            this.Text = nuevoTitulo;
            txtDetalle.Text = nuevoContenido;
            txtDetalle.SelectionStart = 0; // Lleva el scroll arriba al actualizar
            txtDetalle.ScrollToCaret();
        }
    }
}