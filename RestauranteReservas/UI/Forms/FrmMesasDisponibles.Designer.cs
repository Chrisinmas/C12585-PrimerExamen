namespace UI
{
    partial class FrmMesasDisponibles
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.TextBox txtFiltro;
        private System.Windows.Forms.DataGridView dgvMesas;
        private System.Windows.Forms.Button btnReservar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblFiltro = new System.Windows.Forms.Label();
            this.txtFiltro = new System.Windows.Forms.TextBox();
            this.dgvMesas = new System.Windows.Forms.DataGridView();
            this.btnReservar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesas)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblTitulo.Size = new System.Drawing.Size(350, 30);
            this.lblTitulo.Text = "Mesas Disponibles";

            // lblFiltro
            this.lblFiltro.Location = new System.Drawing.Point(12, 55);
            this.lblFiltro.Size = new System.Drawing.Size(120, 23);
            this.lblFiltro.Text = "Filtrar por N° mesa:";
            this.lblFiltro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtFiltro
            this.txtFiltro.Location = new System.Drawing.Point(140, 55);
            this.txtFiltro.Size = new System.Drawing.Size(200, 23);
            this.txtFiltro.TextChanged += new System.EventHandler(this.txtFiltro_TextChanged);

            // dgvMesas
            this.dgvMesas.AllowUserToAddRows = false;
            this.dgvMesas.AllowUserToDeleteRows = false;
            this.dgvMesas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMesas.Location = new System.Drawing.Point(12, 90);
            this.dgvMesas.MultiSelect = false;
            this.dgvMesas.Name = "dgvMesas";
            this.dgvMesas.ReadOnly = true;
            this.dgvMesas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMesas.Size = new System.Drawing.Size(950, 450);
            this.dgvMesas.RowHeadersVisible = false;
            this.dgvMesas.BackgroundColor = System.Drawing.SystemColors.Window;

            // btnReservar
            this.btnReservar.BackColor = System.Drawing.Color.FromArgb(0, 150, 80);
            this.btnReservar.ForeColor = System.Drawing.Color.White;
            this.btnReservar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservar.Location = new System.Drawing.Point(12, 555);
            this.btnReservar.Size = new System.Drawing.Size(140, 35);
            this.btnReservar.Text = "📋 Reservar Mesa";
            this.btnReservar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReservar.Click += new System.EventHandler(this.btnReservar_Click);

            // FrmMesasDisponibles
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 605);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.dgvMesas);
            this.Controls.Add(this.btnReservar);
            this.Name = "FrmMesasDisponibles";
            this.Load += new System.EventHandler(this.FrmMesasDisponibles_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesas)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
