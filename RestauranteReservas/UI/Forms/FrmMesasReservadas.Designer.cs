namespace UI
{
    partial class FrmMesasReservadas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.TextBox txtFiltro;
        private System.Windows.Forms.DataGridView dgvReservas;
        private System.Windows.Forms.Button btnLiberar;
        private System.Windows.Forms.Button btnDetalle;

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
            this.dgvReservas = new System.Windows.Forms.DataGridView();
            this.btnLiberar = new System.Windows.Forms.Button();
            this.btnDetalle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblTitulo.Size = new System.Drawing.Size(350, 30);
            this.lblTitulo.Text = "Mesas Reservadas";

            // lblFiltro
            this.lblFiltro.Location = new System.Drawing.Point(12, 55);
            this.lblFiltro.Size = new System.Drawing.Size(140, 23);
            this.lblFiltro.Text = "Filtrar por nombre cliente:";
            this.lblFiltro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtFiltro
            this.txtFiltro.Location = new System.Drawing.Point(160, 55);
            this.txtFiltro.Size = new System.Drawing.Size(200, 23);
            this.txtFiltro.TextChanged += new System.EventHandler(this.txtFiltro_TextChanged);

            // dgvReservas
            this.dgvReservas.AllowUserToAddRows = false;
            this.dgvReservas.AllowUserToDeleteRows = false;
            this.dgvReservas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReservas.Location = new System.Drawing.Point(12, 90);
            this.dgvReservas.MultiSelect = false;
            this.dgvReservas.Name = "dgvReservas";
            this.dgvReservas.ReadOnly = true;
            this.dgvReservas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservas.Size = new System.Drawing.Size(950, 450);
            this.dgvReservas.RowHeadersVisible = false;
            this.dgvReservas.BackgroundColor = System.Drawing.SystemColors.Window;

            // btnLiberar
            this.btnLiberar.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.btnLiberar.ForeColor = System.Drawing.Color.White;
            this.btnLiberar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiberar.Location = new System.Drawing.Point(12, 555);
            this.btnLiberar.Size = new System.Drawing.Size(140, 35);
            this.btnLiberar.Text = "🔓 Liberar Mesa";
            this.btnLiberar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLiberar.Click += new System.EventHandler(this.btnLiberar_Click);

            // btnDetalle
            this.btnDetalle.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnDetalle.ForeColor = System.Drawing.Color.White;
            this.btnDetalle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetalle.Location = new System.Drawing.Point(165, 555);
            this.btnDetalle.Size = new System.Drawing.Size(120, 35);
            this.btnDetalle.Text = "🔍 Detalle";
            this.btnDetalle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDetalle.Click += new System.EventHandler(this.btnDetalle_Click);

            // FrmMesasReservadas
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 605);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.dgvReservas);
            this.Controls.Add(this.btnLiberar);
            this.Controls.Add(this.btnDetalle);
            this.Name = "FrmMesasReservadas";
            this.Load += new System.EventHandler(this.FrmMesasReservadas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
