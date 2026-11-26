using System;
using System.Linq;
using System.Windows.Forms;
using Restaurante.Negocio;

namespace Restaurante.Presentacion.Administracion
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuariosService servicio = new UsuariosService();

        private sealed record FilaUsuario(
            int Id, string Nombre, string NombreUsuario, string Rol, int RolId);

        public FrmUsuarios()
        {
            InitializeComponent();

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Load += (_, _) => Ejecutar(() =>
            {
                comboBox1.DisplayMember = "Nombre";
                comboBox1.ValueMember = "Id";
                comboBox1.DataSource = new RolesService().Listar();
            });

            dgvUsuarios.SelectionChanged += (_, _) =>
            {
                if (Seleccionado() is FilaUsuario fila)
                {
                    textBox2.Text = fila.Nombre;
                    textBox1.Text = fila.NombreUsuario;
                    comboBox1.SelectedValue = fila.RolId;
                }
            };

            btnGuardar.Click += (_, _) => GuardarUsuario(false);
            btnActualizar.Click += (_, _) => GuardarUsuario(true);
            btnEliminar.Click += (_, _) => EliminarUsuario();
        }

        private FilaUsuario? Seleccionado()
        {
            return dgvUsuarios.SelectedRows.Count == 0
                ? null
                : dgvUsuarios.SelectedRows[0].DataBoundItem as FilaUsuario;
        }

        private void GuardarUsuario(bool actualizar)
        {
            int? id = Seleccionado()?.Id;

            if (actualizar && id == null)
            {
                MessageBox.Show("Selecciona una fila para actualizar.");
                return;
            }

            if (comboBox1.SelectedValue is not int rolId)
            {
                MessageBox.Show("Selecciona un rol.");
                return;
            }

            string nombre = textBox2.Text;
            string nombreUsuario = textBox1.Text;

            if (actualizar && id is int idUsuario)
                Ejecutar(() => servicio.Actualizar(idUsuario, nombre, nombreUsuario, rolId),
                    "Usuario actualizado.");
            else
                Ejecutar(() => servicio.Crear(nombre, nombreUsuario, rolId),
                    "Usuario guardado.");
        }

        private void EliminarUsuario()
        {
            if (Seleccionado() is not FilaUsuario fila)
            {
                MessageBox.Show("Selecciona una fila para eliminar.");
                return;
            }

            if (MessageBox.Show($"¿Eliminar a «{fila.NombreUsuario}»?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                Ejecutar(() => servicio.Eliminar(fila.Id), "Usuario eliminado.");
            }
        }

        private void Ejecutar(Action operacion, string? mensaje = null)
        {
            try
            {
                operacion();

                dgvUsuarios.DataSource = servicio.Listar()
                    .Select(u => new FilaUsuario(u.Id, u.Nombre, u.NombreUsuario,
                        u.Rol?.Nombre ?? "", u.RolId))
                    .ToList();

                if (dgvUsuarios.Columns["RolId"] is DataGridViewColumn colRolId)
                    colRolId.Visible = false;
                if (dgvUsuarios.Columns["NombreUsuario"] is DataGridViewColumn colUsuario)
                    colUsuario.HeaderText = "Nombre de usuario";

                dgvUsuarios.ClearSelection();
                textBox1.Clear();
                textBox2.Clear();
                comboBox1.SelectedIndex = -1;

                if (mensaje != null)
                    MessageBox.Show(mensaje, "Usuarios");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Usuarios");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("No se pudo completar la operación.", "Usuarios");
            }
        }

        // Este evento ya está conectado en tu diseñador.
        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
