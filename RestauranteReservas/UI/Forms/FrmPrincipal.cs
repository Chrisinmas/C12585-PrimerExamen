using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FrmPrincipal : Form
    {
        private FrmRegistroMesas _frmRegistro;
        private FrmMesasDisponibles _frmDisponibles;
        private FrmMesasReservadas _frmReservadas;

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            _frmRegistro = new FrmRegistroMesas();
            _frmDisponibles = new FrmMesasDisponibles();
            _frmReservadas = new FrmMesasReservadas();

            AbrirModulo(_frmRegistro, tabRegistro);
            AbrirModulo(_frmDisponibles, tabDisponibles);
            AbrirModulo(_frmReservadas, tabReservadas);

            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabRegistro)
                _frmRegistro.CargarMesas();
            else if (tabControl.SelectedTab == tabDisponibles)
                _frmDisponibles.CargarMesas();
            else if (tabControl.SelectedTab == tabReservadas)
                _frmReservadas.CargarReservas();
        }

        private void AbrirModulo(Form form, TabPage tab)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            tab.Controls.Add(form);
            form.Show();
        }
    }
}
