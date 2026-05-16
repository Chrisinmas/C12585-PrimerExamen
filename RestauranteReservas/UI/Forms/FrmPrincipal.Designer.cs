namespace UI
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabRegistro;
        private System.Windows.Forms.TabPage tabDisponibles;
        private System.Windows.Forms.TabPage tabReservadas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabRegistro = new System.Windows.Forms.TabPage();
            this.tabDisponibles = new System.Windows.Forms.TabPage();
            this.tabReservadas = new System.Windows.Forms.TabPage();
            this.tabControl.SuspendLayout();
            this.SuspendLayout();

            // tabControl
            this.tabControl.Controls.Add(this.tabRegistro);
            this.tabControl.Controls.Add(this.tabDisponibles);
            this.tabControl.Controls.Add(this.tabReservadas);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1000, 650);

            // tabRegistro
            this.tabRegistro.Name = "tabRegistro";
            this.tabRegistro.Padding = new System.Windows.Forms.Padding(3);
            this.tabRegistro.Text = "Registro de Mesas";
            this.tabRegistro.UseVisualStyleBackColor = true;

            // tabDisponibles
            this.tabDisponibles.Name = "tabDisponibles";
            this.tabDisponibles.Padding = new System.Windows.Forms.Padding(3);
            this.tabDisponibles.Text = "Mesas Disponibles";
            this.tabDisponibles.UseVisualStyleBackColor = true;

            // tabReservadas
            this.tabReservadas.Name = "tabReservadas";
            this.tabReservadas.Padding = new System.Windows.Forms.Padding(3);
            this.tabReservadas.Text = "Mesas Reservadas";
            this.tabReservadas.UseVisualStyleBackColor = true;

            // FrmPrincipal
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Reservas - Restaurante";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
