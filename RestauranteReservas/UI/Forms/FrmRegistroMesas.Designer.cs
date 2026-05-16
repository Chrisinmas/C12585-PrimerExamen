namespace UI
{
    partial class FrmRegistroMesas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.TextBox txtFiltro;
        private System.Windows.Forms.DataGridView dgvMesas;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEditar;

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
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesas)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblTitulo.Size = new System.Drawing.Size(300, 30);
            this.lblTitulo.Text = "Registro de Mesas";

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

            // btnAgregar
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Location = new System.Drawing.Point(12, 555);
            this.btnAgregar.Size = new System.Drawing.Size(120, 35);
            this.btnAgregar.Text = "➕ Agregar";
            this.btnAgregar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            // btnEditar
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Location = new System.Drawing.Point(145, 555);
            this.btnEditar.Size = new System.Drawing.Size(120, 35);
            this.btnEditar.Text = "✏️ Editar";
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            // FrmRegistroMesas
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 605);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.dgvMesas);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnEditar);
            this.Name = "FrmRegistroMesas";
            this.Load += new System.EventHandler(this.FrmRegistroMesas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesas)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
