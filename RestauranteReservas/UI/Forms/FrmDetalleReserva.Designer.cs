namespace UI
{
    partial class FrmDetalleReserva
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNumeroMesa;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.Label lblSeccion;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.Label lblIdentificacion;
        private System.Windows.Forms.Label lblFechaReserva;
        private System.Windows.Forms.Label lblComensales;
        private System.Windows.Forms.Label lblDeposito;
        private System.Windows.Forms.Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNumeroMesa = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblSeccion = new System.Windows.Forms.Label();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.lblIdentificacion = new System.Windows.Forms.Label();
            this.lblFechaReserva = new System.Windows.Forms.Label();
            this.lblComensales = new System.Windows.Forms.Label();
            this.lblDeposito = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            int x = 20, ancho = 460, alto = 26, margen = 34, inicio = 55;

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(x, 12);
            this.lblTitulo.Size = new System.Drawing.Size(ancho, 32);
            this.lblTitulo.Text = "Detalle de Reserva";

            void AddLabel(System.Windows.Forms.Label lbl, int pos)
            {
                lbl.Location = new System.Drawing.Point(x, inicio + margen * pos);
                lbl.Size = new System.Drawing.Size(ancho, alto);
                lbl.Font = new System.Drawing.Font("Segoe UI", 10F);
                lbl.Text = "";
            }

            AddLabel(this.lblNumeroMesa, 0);
            AddLabel(this.lblEstado, 1);
            AddLabel(this.lblCapacidad, 2);
            AddLabel(this.lblSeccion, 3);
            AddLabel(this.lblNombreCliente, 4);
            AddLabel(this.lblIdentificacion, 5);
            AddLabel(this.lblFechaReserva, 6);
            AddLabel(this.lblComensales, 7);

            // lblDeposito (destacado)
            this.lblDeposito.Location = new System.Drawing.Point(x, inicio + margen * 8);
            this.lblDeposito.Size = new System.Drawing.Size(ancho, 34);
            this.lblDeposito.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDeposito.BackColor = System.Drawing.Color.FromArgb(220, 255, 220);
            this.lblDeposito.Text = "";
            this.lblDeposito.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // btnCerrar
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Location = new System.Drawing.Point(x, inicio + margen * 9 + 10);
            this.btnCerrar.Size = new System.Drawing.Size(120, 35);
            this.btnCerrar.Text = "✔ Cerrar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, inicio + margen * 9 + 70);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNumeroMesa);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblCapacidad);
            this.Controls.Add(this.lblSeccion);
            this.Controls.Add(this.lblNombreCliente);
            this.Controls.Add(this.lblIdentificacion);
            this.Controls.Add(this.lblFechaReserva);
            this.Controls.Add(this.lblComensales);
            this.Controls.Add(this.lblDeposito);
            this.Controls.Add(this.btnCerrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDetalleReserva";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Detalle de Reserva";
            this.Load += new System.EventHandler(this.FrmDetalleReserva_Load);
            this.ResumeLayout(false);
        }
    }
}
