namespace UI
{
    partial class FrmMesa
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNumeroMesa;
        private System.Windows.Forms.TextBox txtNumeroMesa;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.TextBox txtCapacidad;
        private System.Windows.Forms.Label lblSeccion;
        private System.Windows.Forms.TextBox txtSeccion;
        private System.Windows.Forms.Label lblPrecioPorPersona;
        private System.Windows.Forms.TextBox txtPrecioPorPersona;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNumeroMesa = new System.Windows.Forms.Label();
            this.txtNumeroMesa = new System.Windows.Forms.TextBox();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.txtCapacidad = new System.Windows.Forms.TextBox();
            this.lblSeccion = new System.Windows.Forms.Label();
            this.txtSeccion = new System.Windows.Forms.TextBox();
            this.lblPrecioPorPersona = new System.Windows.Forms.Label();
            this.txtPrecioPorPersona = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            int col1 = 20, col2 = 180, ancho = 250, altoCtrl = 27, margen = 45, inicio = 60;

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(col1, 12);
            this.lblTitulo.Size = new System.Drawing.Size(420, 30);
            this.lblTitulo.Text = "Mesa";

            // lblNumeroMesa
            this.lblNumeroMesa.Location = new System.Drawing.Point(col1, inicio);
            this.lblNumeroMesa.Size = new System.Drawing.Size(150, altoCtrl);
            this.lblNumeroMesa.Text = "Número de mesa: *";
            this.lblNumeroMesa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtNumeroMesa
            this.txtNumeroMesa.Location = new System.Drawing.Point(col2, inicio);
            this.txtNumeroMesa.Size = new System.Drawing.Size(ancho, altoCtrl);

            // lblCapacidad
            this.lblCapacidad.Location = new System.Drawing.Point(col1, inicio + margen);
            this.lblCapacidad.Size = new System.Drawing.Size(150, altoCtrl);
            this.lblCapacidad.Text = "Capacidad: *";
            this.lblCapacidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtCapacidad
            this.txtCapacidad.Location = new System.Drawing.Point(col2, inicio + margen);
            this.txtCapacidad.Size = new System.Drawing.Size(ancho, altoCtrl);

            // lblSeccion
            this.lblSeccion.Location = new System.Drawing.Point(col1, inicio + margen * 2);
            this.lblSeccion.Size = new System.Drawing.Size(150, altoCtrl);
            this.lblSeccion.Text = "Sección: *";
            this.lblSeccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtSeccion
            this.txtSeccion.Location = new System.Drawing.Point(col2, inicio + margen * 2);
            this.txtSeccion.Size = new System.Drawing.Size(ancho, altoCtrl);

            // lblPrecioPorPersona
            this.lblPrecioPorPersona.Location = new System.Drawing.Point(col1, inicio + margen * 3);
            this.lblPrecioPorPersona.Size = new System.Drawing.Size(155, altoCtrl);
            this.lblPrecioPorPersona.Text = "Precio por persona: *";
            this.lblPrecioPorPersona.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtPrecioPorPersona
            this.txtPrecioPorPersona.Location = new System.Drawing.Point(col2, inicio + margen * 3);
            this.txtPrecioPorPersona.Size = new System.Drawing.Size(ancho, altoCtrl);

            // btnGuardar
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Location = new System.Drawing.Point(col1, inicio + margen * 4 + 10);
            this.btnGuardar.Size = new System.Drawing.Size(120, 35);
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnCancelar
            this.btnCancelar.BackColor = System.Drawing.Color.Gray;
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(col1 + 130, inicio + margen * 4 + 10);
            this.btnCancelar.Size = new System.Drawing.Size(120, 35);
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // FrmMesa
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, inicio + margen * 4 + 70);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNumeroMesa);
            this.Controls.Add(this.txtNumeroMesa);
            this.Controls.Add(this.lblCapacidad);
            this.Controls.Add(this.txtCapacidad);
            this.Controls.Add(this.lblSeccion);
            this.Controls.Add(this.txtSeccion);
            this.Controls.Add(this.lblPrecioPorPersona);
            this.Controls.Add(this.txtPrecioPorPersona);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMesa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.FrmMesa_Load);
            this.ResumeLayout(false);
        }
    }
}
