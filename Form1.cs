using System;
using System.Windows.Forms;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace TPFinal_PVA_Consudec
{
    public partial class Form1 : Form
    {
        // Variable privada para almacenar el ID del estudiante actualmente en edición
        private int estudianteActualId = 0;

        public Form1()
        {
            InitializeComponent();

            // Conectar evento de carga del formulario
            this.Load += new EventHandler(Form1_Load);

            // Conectar evento de click en el DataGridView
            this.dgvInscripcionEstudiantes.CellClick += new DataGridViewCellEventHandler(dgvInscripcionEstudiantes_CellClick);
        }

        // =======================================================
        // MÉTODOS AUXILIARES Y GESTIÓN DE VISTA
        // =======================================================

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDNI.Clear();
            txtLegajo.Clear();

            // Resetear el ID después de Ingresar o Modificar
            estudianteActualId = 0;

            // Limpiar la selección en el DataGridView
            dgvInscripcionEstudiantes.ClearSelection();

            txtNombre.Focus();
        }

        // Método para alternar la visibilidad de los campos y botones según el modo
        private void ToggleCamposPersonales(bool show)
        {
            // Ocultar/Mostrar etiquetas y campos personales
            lblNombre.Visible = show;
            txtNombre.Visible = show;
            lblApellido.Visible = show;
            txtApellido.Visible = show;

            // Ocultar/Mostrar botones de acción principales
            btnIngresar.Visible = show;
            btnModificar.Visible = show;
            btnConsultar.Visible = show;

            // Mostrar/Ocultar botones de control del flujo de búsqueda
            btnEnviar.Visible = !show;
            btnCancelarBusqueda.Visible = !show;

            // Si estamos volviendo al estado inicial, limpiamos los campos
            if (show)
            {
                LimpiarCampos();
            }
        }

        // Método para poblar el DataGridView
        private void CargarEstudiantesDataGridView()
        {
            List<Estudiante> listaEstudiantes = EstudianteDB.ObtenerTodosEstudiantes();

            dgvInscripcionEstudiantes.DataSource = null;
            dgvInscripcionEstudiantes.DataSource = listaEstudiantes;

            // Ocultar la columna ID
            if (dgvInscripcionEstudiantes.Columns.Contains("IdEstudiante"))
            {
                dgvInscripcionEstudiantes.Columns["IdEstudiante"].Visible = false;
            }

            // Ajustar el ancho de las columnas
            dgvInscripcionEstudiantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Función auxiliar para seleccionar la fila en el DataGridView por ID
        private void SeleccionarFilaPorID(int id)
        {
            dgvInscripcionEstudiantes.ClearSelection();
            foreach (DataGridViewRow row in dgvInscripcionEstudiantes.Rows)
            {
                if (row.Cells["IdEstudiante"].Value != null &&
                    Convert.ToInt32(row.Cells["IdEstudiante"].Value) == id)
                {
                    row.Selected = true;
                    dgvInscripcionEstudiantes.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        // =======================================================
        // EVENTOS DE LA UI
        // =======================================================

        private void dgvInscripcionEstudiantes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvInscripcionEstudiantes.Rows[e.RowIndex];

            if (row.Cells["IdEstudiante"].Value != null)
            {
                estudianteActualId = Convert.ToInt32(row.Cells["IdEstudiante"].Value);

                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? string.Empty;
                txtApellido.Text = row.Cells["Apellido"].Value?.ToString() ?? string.Empty;
                txtDNI.Text = row.Cells["DNI"].Value?.ToString() ?? string.Empty;
                txtLegajo.Text = row.Cells["Legajo"].Value?.ToString() ?? string.Empty;
            }
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Cargar la lista de estudiantes al iniciar el formulario
            CargarEstudiantesDataGridView();

            // Asegurar que la vista inicial sea la de ingreso de datos
            ToggleCamposPersonales(true);
        }

        // =======================================================
        // BOTONES DE ACCIÓN
        // =======================================================

        private void btnIngresar_Click(object? sender, EventArgs e)
        {
            // Validar que todos los campos estén completos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtDNI.Text) ||
                string.IsNullOrWhiteSpace(txtLegajo.Text))
            {
                MessageBox.Show("Debe completar todos los campos para el registro.",
                    "Error de Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Crear nuevo estudiante
            Estudiante nuevoEstudiante = new Estudiante
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                DNI = txtDNI.Text.Trim(),
                Legajo = txtLegajo.Text.Trim()
            };

            // Intentar insertar en la base de datos
            bool exito = EstudianteDB.InsertarEstudiante(nuevoEstudiante);

            if (exito)
            {
                MessageBox.Show("Estudiante registrado exitosamente.",
                    "Registro Completado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                CargarEstudiantesDataGridView();
                LimpiarCampos();
            }
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            // Cambiar al modo de consulta
            ToggleCamposPersonales(false);

            // Limpiar los campos de búsqueda
            txtDNI.Clear();
            txtLegajo.Clear();

            // Colocar el foco en el campo DNI
            txtDNI.Focus();

            MessageBox.Show("Ingrese DNI o Legajo y presione ENVIAR.",
                "Modo Consulta Activo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnEnviar_Click(object? sender, EventArgs e)
        {
            // Obtener el valor de búsqueda (puede ser DNI o Legajo)
            string busqueda = string.IsNullOrWhiteSpace(txtDNI.Text) ?
                              txtLegajo.Text.Trim() :
                              txtDNI.Text.Trim();

            if (string.IsNullOrWhiteSpace(busqueda))
            {
                MessageBox.Show("Debe ingresar el DNI o Legajo para la búsqueda.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Buscar el estudiante
            Estudiante? estudianteEncontrado = EstudianteDB.ObtenerEstudiantePorDNIoLegajo(busqueda);

            // Volver a la vista principal
            ToggleCamposPersonales(true);

            // Evaluar el resultado
            if (estudianteEncontrado != null)
            {
                // Estudiante encontrado
                estudianteActualId = estudianteEncontrado.IdEstudiante;
                txtNombre.Text = estudianteEncontrado.Nombre;
                txtApellido.Text = estudianteEncontrado.Apellido;
                txtDNI.Text = estudianteEncontrado.DNI;
                txtLegajo.Text = estudianteEncontrado.Legajo;

                // Resaltar en el DataGridView
                SeleccionarFilaPorID(estudianteEncontrado.IdEstudiante);

                MessageBox.Show("Estudiante encontrado. Puede modificar los datos.",
                    "Consulta Exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                // Estudiante no encontrado
                LimpiarCampos();
                MessageBox.Show($"Estudiante no encontrado con DNI/Legajo: {busqueda}.",
                    "Sin Resultados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCancelarBusqueda_Click(object? sender, EventArgs e)
        {
            // Cancelar el modo de consulta y volver a la vista normal
            ToggleCamposPersonales(true);
            LimpiarCampos();
        }

        private void btnModificar_Click(object? sender, EventArgs e)
        {
            // Validar que hay un estudiante seleccionado
            if (estudianteActualId == 0)
            {
                MessageBox.Show("Debe Consultar o seleccionar un estudiante antes de Modificar.",
                    "Error de Operación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Validar que todos los campos estén completos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtDNI.Text) ||
                string.IsNullOrWhiteSpace(txtLegajo.Text))
            {
                MessageBox.Show("Debe completar todos los campos para la modificación.",
                    "Error de Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Crear objeto con los datos modificados
            Estudiante estudianteModificado = new Estudiante
            {
                IdEstudiante = estudianteActualId,
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                DNI = txtDNI.Text.Trim(),
                Legajo = txtLegajo.Text.Trim()
            };

            // Intentar actualizar en la base de datos
            bool exito = EstudianteDB.ActualizarEstudiante(estudianteModificado);

            if (exito)
            {
                MessageBox.Show("Estudiante modificado exitosamente.",
                    "Modificación Completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                CargarEstudiantesDataGridView();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Fallo al modificar el estudiante. Revise la Base de Datos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnInscripciones_Click(object? sender, EventArgs e)
        {
            // Abrir el formulario de inscripciones
            FormInscripcion formInscripcion = new FormInscripcion();
            formInscripcion.ShowDialog();

            // Recargar estudiantes al volver (por si se modificó algo)
            CargarEstudiantesDataGridView();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Confirmar antes de salir
            DialogResult resultado = MessageBox.Show("¿Está seguro que desea salir?",
                "Confirmar Salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}