using Restaurante.Presentacion.Administracion.Productos;
using System.Runtime.CompilerServices;

namespace Restaurante
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frmProductos = new FrmListaProductos();
            frmProductos.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using var ventana = new Restaurante.Presentacion.Administracion.FrmRoles();
            ventana.ShowDialog(this);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            using var ventana = new Restaurante.Presentacion.Administracion.FrmUsuarios();
            ventana.ShowDialog(this);
        }
    }
}
