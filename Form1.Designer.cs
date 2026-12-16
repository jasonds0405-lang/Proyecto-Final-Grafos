namespace Proyecto_Final
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si se deben administrar los recursos managed; false de lo contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            panelControles = new Panel();
            lblTituloControles = new Label();
            lblOrigen = new Label();
            cmbOrigen = new ComboBox();
            lblDestino = new Label();
            cmbDestino = new ComboBox();
            btnDijkstra = new Button();
            btnFloyd = new Button();
            btnWarshall = new Button();
            btnLimpiar = new Button();
            panelMapa = new Panel();
            txtResultados = new TextBox();
            panelControles.SuspendLayout();
            SuspendLayout();
            // 
            // panelControles
            // 
            panelControles.BackColor = Color.FromArgb(240, 242, 245);
            panelControles.BorderStyle = BorderStyle.FixedSingle;
            panelControles.Controls.Add(lblTituloControles);
            panelControles.Controls.Add(lblOrigen);
            panelControles.Controls.Add(cmbOrigen);
            panelControles.Controls.Add(lblDestino);
            panelControles.Controls.Add(cmbDestino);
            panelControles.Controls.Add(btnDijkstra);
            panelControles.Controls.Add(btnFloyd);
            panelControles.Controls.Add(btnWarshall);
            panelControles.Controls.Add(btnLimpiar);
            panelControles.Location = new Point(1, 20);
            panelControles.Margin = new Padding(3, 4, 3, 4);
            panelControles.Name = "panelControles";
            panelControles.Size = new Size(354, 809);
            panelControles.TabIndex = 0;
            // 
            // lblTituloControles
            // 
            lblTituloControles.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTituloControles.Location = new Point(17, 20);
            lblTituloControles.Name = "lblTituloControles";
            lblTituloControles.Size = new Size(320, 40);
            lblTituloControles.TabIndex = 0;
            lblTituloControles.Text = "CONTROL DE NAVEGACIÓN";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Font = new Font("Segoe UI", 9.5F);
            lblOrigen.Location = new Point(17, 87);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(126, 21);
            lblOrigen.TabIndex = 1;
            lblOrigen.Text = "Lugar de Origen:";
            // 
            // cmbOrigen
            // 
            cmbOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigen.Font = new Font("Segoe UI", 10F);
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Location = new Point(21, 120);
            cmbOrigen.Margin = new Padding(3, 4, 3, 4);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.Size = new Size(314, 31);
            cmbOrigen.TabIndex = 2;
            cmbOrigen.SelectedIndexChanged += cmbOrigen_SelectedIndexChanged;
            // 
            // lblDestino
            // 
            lblDestino.AutoSize = true;
            lblDestino.Font = new Font("Segoe UI", 9.5F);
            lblDestino.Location = new Point(17, 180);
            lblDestino.Name = "lblDestino";
            lblDestino.Size = new Size(131, 21);
            lblDestino.TabIndex = 3;
            lblDestino.Text = "Lugar de Destino:";
            // 
            // cmbDestino
            // 
            cmbDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestino.Font = new Font("Segoe UI", 10F);
            cmbDestino.FormattingEnabled = true;
            cmbDestino.Location = new Point(21, 213);
            cmbDestino.Margin = new Padding(3, 4, 3, 4);
            cmbDestino.Name = "cmbDestino";
            cmbDestino.Size = new Size(314, 31);
            cmbDestino.TabIndex = 4;
            // 
            // btnDijkstra
            // 
            btnDijkstra.BackColor = Color.FromArgb(37, 99, 235);
            btnDijkstra.FlatStyle = FlatStyle.Flat;
            btnDijkstra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDijkstra.ForeColor = Color.White;
            btnDijkstra.Location = new Point(21, 293);
            btnDijkstra.Margin = new Padding(3, 4, 3, 4);
            btnDijkstra.Name = "btnDijkstra";
            btnDijkstra.Size = new Size(314, 60);
            btnDijkstra.TabIndex = 5;
            btnDijkstra.Text = "1. Calcular Ruta (Dijkstra)";
            btnDijkstra.UseVisualStyleBackColor = false;
            btnDijkstra.Click += btnDijkstra_Click;
            // 
            // btnFloyd
            // 
            btnFloyd.BackColor = Color.FromArgb(16, 185, 129);
            btnFloyd.FlatStyle = FlatStyle.Flat;
            btnFloyd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFloyd.ForeColor = Color.White;
            btnFloyd.Location = new Point(21, 373);
            btnFloyd.Margin = new Padding(3, 4, 3, 4);
            btnFloyd.Name = "btnFloyd";
            btnFloyd.Size = new Size(314, 60);
            btnFloyd.TabIndex = 6;
            btnFloyd.Text = "2. Todas las Rutas (Floyd)";
            btnFloyd.UseVisualStyleBackColor = false;
            btnFloyd.Click += btnFloyd_Click;
            // 
            // btnWarshall
            // 
            btnWarshall.BackColor = Color.FromArgb(245, 158, 11);
            btnWarshall.FlatStyle = FlatStyle.Flat;
            btnWarshall.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnWarshall.ForeColor = Color.White;
            btnWarshall.Location = new Point(21, 453);
            btnWarshall.Margin = new Padding(3, 4, 3, 4);
            btnWarshall.Name = "btnWarshall";
            btnWarshall.Size = new Size(314, 60);
            btnWarshall.TabIndex = 7;
            btnWarshall.Text = "3. Verificar Conexión (Warshall)";
            btnWarshall.UseVisualStyleBackColor = false;
            btnWarshall.Click += btnWarshall_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(21, 547);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(314, 53);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar Mapa";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // panelMapa
            // 
            panelMapa.BackColor = Color.FromArgb(245, 247, 250);
            panelMapa.BorderStyle = BorderStyle.FixedSingle;
            panelMapa.Location = new Point(362, 20);
            panelMapa.Margin = new Padding(3, 4, 3, 4);
            panelMapa.Name = "panelMapa";
            panelMapa.Size = new Size(812, 809);
            panelMapa.TabIndex = 1;
            panelMapa.Paint += PanelMapa_Paint;
            // 
            // txtResultados
            // 
            txtResultados.BackColor = Color.FromArgb(30, 41, 59);
            txtResultados.Font = new Font("Consolas", 9.5F);
            txtResultados.ForeColor = Color.White;
            txtResultados.Location = new Point(1182, 16);
            txtResultados.Margin = new Padding(3, 4, 3, 4);
            txtResultados.Multiline = true;
            txtResultados.Name = "txtResultados";
            txtResultados.ReadOnly = true;
            txtResultados.ScrollBars = ScrollBars.Vertical;
            txtResultados.Size = new Size(381, 812);
            txtResultados.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1566, 860);
            Controls.Add(txtResultados);
            Controls.Add(panelMapa);
            Controls.Add(panelControles);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Proyecto Final: Sistema de Rutas Inteligentes - Ciudad Simulada";
            panelControles.ResumeLayout(false);
            panelControles.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelControles;
        private System.Windows.Forms.Label lblTituloControles;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.ComboBox cmbOrigen;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.ComboBox cmbDestino;
        private System.Windows.Forms.Button btnDijkstra;
        private System.Windows.Forms.Button btnFloyd;
        private System.Windows.Forms.Button btnWarshall;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel panelMapa;
        private System.Windows.Forms.TextBox txtResultados;
    }
}