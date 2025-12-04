using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TPFinal_PVA_Consudec
{
    public partial class FormInscripcion : Form
    {
        public FormInscripcion()
        {
            InitializeComponent();
            this.Load += FormInscripcion_Load;
        }

        private void FormInscripcion_Load(object? sender, EventArgs e)
        {
            CargarEstudiantes();
            CargarMaterias();
            CargarInscripciones();

            // Configurar eventos
            cmbEstudiantes.SelectedIndexChanged += CmbEstudiantes_SelectedIndexChanged;
        }

        private void CargarEstudiantes()
        {
            List<Estudiante> estudiantes = EstudianteDB.ObtenerTodosEstudiantes();

            cmbEstudiantes.DataSource = null;
            cmbEstudiantes.DataSource = estudiantes;
            cmbEstudiantes.DisplayMember = "Apellido";
            cmbEstudiantes.ValueMember = "IdEstudiante";

            if (estudiantes.Count > 0)
            {
                cmbEstudiantes.SelectedIndex = -1; // No seleccionar ninguno al inicio
            }
        }

        private void CargarMaterias()
        {
            List<Materia> materias = MateriaDB.ObtenerTodasMaterias();

            lstMaterias.Items.Clear();
            foreach (Materia materia in materias)
            {
                lstMaterias.Items.Add(materia);
            }
        }

        private void CargarInscripciones()
        {
            List<Inscripcion> inscripciones = InscripcionDB.ObtenerTodasInscripciones();

            dgvInscripciones.DataSource = null;
            dgvInscripciones.DataSource = inscripciones;

            // Ocultar columnas innecesarias
            if (dgvInscripciones.Columns.Contains("IdInscripcion"))
                dgvInscripciones.Columns["IdInscripcion"].Visible = false;
            if (dgvInscripciones.Columns.Contains("IdEstudiante"))
                dgvInscripciones.Columns["IdEstudiante"].Visible = false;
            if (dgvInscripciones.Columns.Contains("IdMateria"))
                dgvInscripciones.Columns["IdMateria"].Visible = false;

            // Configurar nombres de columnas
            if (dgvInscripciones.Columns.Contains("NombreEstudiante"))
                dgvInscripciones.Columns["NombreEstudiante"].HeaderText = "Nombre";
            if (dgvInscripciones.Columns.Contains("ApellidoEstudiante"))
                dgvInscripciones.Columns["ApellidoEstudiante"].HeaderText = "Apellido";
            if (dgvInscripciones.Columns.Contains("NombreMateria"))
                dgvInscripciones.Columns["NombreMateria"].HeaderText = "Materia";
            if (dgvInscripciones.Columns.Contains("FechaInscripcion"))
                dgvInscripciones.Columns["FechaInscripcion"].HeaderText = "Fecha";

            dgvInscripciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CmbEstudiantes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbEstudiantes.SelectedIndex >= 0)
            {
                Estudiante? estudiante = cmbEstudiantes.SelectedItem as Estudiante;
                if (estudiante != null)
                {
                    txtDatosEstudiante.Text = $"Nombre: {estudiante.Nombre} {estudiante.Apellido}\r\n" +
                                             $"DNI: {estudiante.DNI}\r\n" +
                                             $"Legajo: {estudiante.Legajo}";

                    // Cargar materias del estudiante
                    CargarMateriasEstudiante(estudiante.IdEstudiante);
                }
            }
            else
            {
                txtDatosEstudiante.Clear();
                lstMateriasInscritas.Items.Clear();
            }
        }

        private void CargarMateriasEstudiante(int idEstudiante)
        {
            List<Inscripcion> inscripciones = InscripcionDB.ObtenerInscripcionesPorEstudiante(idEstudiante);

            lstMateriasInscritas.Items.Clear();
            foreach (Inscripcion inscripcion in inscripciones)
            {
                lstMateriasInscritas.Items.Add($"{inscripcion.NombreMateria} - {inscripcion.FechaInscripcion:dd/MM/yyyy}");
            }
        }

        private void lstMaterias_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstMaterias.SelectedIndex >= 0)
            {
                Materia? materia = lstMaterias.SelectedItem as Materia;
                if (materia != null)
                {
                    txtDetalleMateria.Text = $"Materia: {materia.NombreMateria}\r\n\r\n" +
                                            $"Descripción: {materia.Descripcion}\r\n\r\n" +
                                            $"Horario: {materia.Horario}\r\n\r\n" +
                                            $"Requisitos: {materia.RequisitosPrevios}";
                }
            }
            else
            {
                txtDetalleMateria.Clear();
            }
        }

        private void btnInscribir_Click(object? sender, EventArgs e)
        {
            // Validar que haya un estudiante seleccionado
            if (cmbEstudiantes.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un estudiante.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Validar que haya una materia seleccionada
            if (lstMaterias.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una materia.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Estudiante? estudiante = cmbEstudiantes.SelectedItem as Estudiante;
            Materia? materia = lstMaterias.SelectedItem as Materia;

            if (estudiante != null && materia != null)
            {
                // Verificar si ya está inscrito
                if (InscripcionDB.EstudianteYaInscrito(estudiante.IdEstudiante, materia.IdMateria))
                {
                    MessageBox.Show("El estudiante ya está inscrito en esta materia.",
                        "Inscripción Duplicada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Intentar inscribir
                bool exito = InscripcionDB.InscribirEstudiante(estudiante.IdEstudiante, materia.IdMateria);

                if (exito)
                {
                    MessageBox.Show($"Estudiante {estudiante.Nombre} {estudiante.Apellido} inscrito exitosamente en {materia.NombreMateria}.",
                        "Inscripción Exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Recargar datos
                    CargarMateriasEstudiante(estudiante.IdEstudiante);
                    CargarInscripciones();

                    // Limpiar selección de materia
                    lstMaterias.ClearSelected();
                }
            }
        }

        private void btnEliminarInscripcion_Click(object? sender, EventArgs e)
        {
            if (dgvInscripciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una inscripción para eliminar.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvInscripciones.SelectedRows[0];
            if (row.Cells["IdInscripcion"].Value != null)
            {
                int idInscripcion = Convert.ToInt32(row.Cells["IdInscripcion"].Value);
                string nombreEstudiante = row.Cells["NombreEstudiante"].Value?.ToString() ?? "";
                string apellidoEstudiante = row.Cells["ApellidoEstudiante"].Value?.ToString() ?? "";
                string nombreMateria = row.Cells["NombreMateria"].Value?.ToString() ?? "";

                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar la inscripción de {nombreEstudiante} {apellidoEstudiante} en {nombreMateria}?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    bool exito = InscripcionDB.EliminarInscripcion(idInscripcion);

                    if (exito)
                    {
                        MessageBox.Show("Inscripción eliminada exitosamente.",
                            "Eliminación Exitosa",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Recargar datos
                        CargarInscripciones();
                        if (cmbEstudiantes.SelectedItem is Estudiante estudiante)
                        {
                            CargarMateriasEstudiante(estudiante.IdEstudiante);
                        }
                    }
                }
            }
        }

        private void btnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}