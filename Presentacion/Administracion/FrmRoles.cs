using System;
using System.Windows.Forms;
using Restaurante.Datos.Entidades;
using Restaurante.Negocio;

namespace Restaurante.Presentacion.Administracion
{
    public partial class FrmRoles : Form
    {
        private readonly RolesService servicio = new RolesService();

        public FrmRoles()
        {
            InitializeComponent();
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvRoles.SelectionChanged += (s, e) =>
            {
                if (RolSeleccionado() is Rol rol)
                    txtNombre.Text = rol.Nombre;
            };

            btnGuardar.Click += (s, e) =>
                Ejecutar(() => servicio.Crear(txtNombre.Text), "Rol guardado.");

            btnActualizar.Click += (s, e) =>
            {
                if (RolSeleccionado() is not Rol rol)
                {
                    MessageBox.Show("Selecciona un rol para actualizar.");
                    return;
                }

                Ejecutar(() => servicio.Actualizar(rol.Id, txtNombre.Text),
                    "Rol actualizado.");
            };

            btnEliminar.Click += (s, e) =>
            {
                if (RolSeleccionado() is not Rol rol)
                {
                    MessageBox.Show("Selecciona un rol para eliminar.");
                    return;
                }

                if (MessageBox.Show($"¿Eliminar el rol «{rol.Nombre}»?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    Ejecutar(() => servicio.Eliminar(rol.Id), "Rol eliminado.");
                }
            };
        }

        private void FrmRoles_Load(object sender, EventArgs e)
        {
            Ejecutar(() => { });
        }

        private Rol? RolSeleccionado()
        {
            return dgvRoles.SelectedRows.Count == 0
                ? null
                : dgvRoles.SelectedRows[0].DataBoundItem as Rol;
        }

        private void Ejecutar(Action operacion, string? mensaje = null)
        {
            try
            {
                operacion();
                dgvRoles.DataSource = servicio.Listar();
                dgvRoles.ClearSelection();
                txtNombre.Clear();

                if (mensaje != null)
                    MessageBox.Show(mensaje, "Roles");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Roles");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("No se pudo completar la operación.", "Roles");
            }
        }
    }
}
