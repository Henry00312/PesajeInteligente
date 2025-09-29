using PesajeInteligente.Controllers;
using PesajeInteligente.Models;

namespace PesajeInteligente.Views
{
    public class FormCompanyEditor : Form
    {
        private EmpresaController _empresaController;
        private Empresa _empresa;
        private bool _isEditing;
        private Panel panelHeader;
        private Panel panelContent;
        private Panel panelFooter;

        public FormCompanyEditor(Empresa empresa = null)
        {
            InitializeComponent();
            _empresaController = new EmpresaController();
            _empresa = empresa ?? new Empresa();
            _isEditing = empresa != null;

            ConfigureForm();
            LoadEmpresaData();
        }

        private void InitializeComponent()
        {
            this.labelTitulo = new Label();
            this.labelSubtitulo = new Label();
            this.labelNombre = new Label();
            this.textBoxNombre = new TextBox();
            this.labelCodigo = new Label();
            this.numericUpDownCodigo = new NumericUpDown();
            this.labelDireccion = new Label();
            this.textBoxDireccion = new TextBox();
            this.labelTelefono = new Label();
            this.textBoxTelefono = new TextBox();
            this.labelCiudad = new Label();
            this.textBoxCiudad = new TextBox();
            this.labelDepartamento = new Label();
            this.textBoxDepartamento = new TextBox();
            this.labelPais = new Label();
            this.textBoxPais = new TextBox();
            this.buttonGuardar = new Button();
            this.buttonCancelar = new Button();
            this.panelHeader = new Panel();
            this.panelContent = new Panel();
            this.panelFooter = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCodigo)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.Text = "Editor de Empresa";
            this.ClientSize = new Size(600, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 240, 245);
            this.Font = new Font("Segoe UI", 9F);

            // Panel Header
            this.panelHeader.BackColor = Color.FromArgb(227, 30, 36); // Rojo Pesaje Inteligente
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 90;

            // Label Título
            this.labelTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.labelTitulo.ForeColor = Color.White;
            this.labelTitulo.Location = new Point(20, 15);
            this.labelTitulo.AutoSize = true;

            // Label Subtítulo
            this.labelSubtitulo.Text = "Complete la información de la empresa";
            this.labelSubtitulo.ForeColor = Color.FromArgb(220, 230, 240);
            this.labelSubtitulo.Location = new Point(20, 50);
            this.labelSubtitulo.AutoSize = true;

            this.panelHeader.Controls.Add(this.labelTitulo);
            this.panelHeader.Controls.Add(this.labelSubtitulo);

            // Panel Content
            this.panelContent.BackColor = Color.White;
            this.panelContent.Location = new Point(20, 110);
            this.panelContent.Size = new Size(560, 350);
            this.panelContent.Padding = new Padding(20);

            // Campos del formulario con mejor estilo
            int yPosition = 20;
            int spacing = 55;

            // Nombre
            this.labelNombre.Text = "Nombre *";
            this.labelNombre.Location = new Point(20, yPosition);
            this.labelNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.labelNombre.ForeColor = Color.FromArgb(52, 73, 94);
            this.labelNombre.AutoSize = true;

            this.textBoxNombre.Location = new Point(20, yPosition + 22);
            this.textBoxNombre.Size = new Size(520, 27);
            this.textBoxNombre.Font = new Font("Segoe UI", 10F);
            this.textBoxNombre.BorderStyle = BorderStyle.FixedSingle;
            yPosition += spacing;

            // Código
            this.labelCodigo.Text = "Código *";
            this.labelCodigo.Location = new Point(20, yPosition);
            this.labelCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.labelCodigo.ForeColor = Color.FromArgb(52, 73, 94);
            this.labelCodigo.AutoSize = true;

            this.numericUpDownCodigo.Location = new Point(20, yPosition + 22);
            this.numericUpDownCodigo.Size = new Size(150, 27);
            this.numericUpDownCodigo.Font = new Font("Segoe UI", 10F);
            this.numericUpDownCodigo.Minimum = 1;
            this.numericUpDownCodigo.Maximum = int.MaxValue;
            this.numericUpDownCodigo.Value = 1;
            yPosition += spacing;

            // Dirección
            this.labelDireccion.Text = "Dirección";
            this.labelDireccion.Location = new Point(20, yPosition);
            this.labelDireccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.labelDireccion.ForeColor = Color.FromArgb(52, 73, 94);
            this.labelDireccion.AutoSize = true;

            this.textBoxDireccion.Location = new Point(20, yPosition + 22);
            this.textBoxDireccion.Size = new Size(520, 27);
            this.textBoxDireccion.Font = new Font("Segoe UI", 10F);
            this.textBoxDireccion.BorderStyle = BorderStyle.FixedSingle;
            yPosition += spacing;

            // Teléfono y Ciudad en la misma fila
            this.labelTelefono.Text = "Teléfono";
            this.labelTelefono.Location = new Point(20, yPosition);
            this.labelTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.labelTelefono.ForeColor = Color.FromArgb(52, 73, 94);
            this.labelTelefono.AutoSize = true;

            this.textBoxTelefono.Location = new Point(20, yPosition + 22);
            this.textBoxTelefono.Size = new Size(250, 27);
            this.textBoxTelefono.Font = new Font("Segoe UI", 10F);
            this.textBoxTelefono.BorderStyle = BorderStyle.FixedSingle;

            this.labelCiudad.Text = "Ciudad";
            this.labelCiudad.Location = new Point(290, yPosition);
            this.labelCiudad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.labelCiudad.ForeColor = Color.FromArgb(52, 73, 94);
            this.labelCiudad.AutoSize = true;

            this.textBoxCiudad.Location = new Point(290, yPosition + 22);
            this.textBoxCiudad.Size = new Size(250, 27);
            this.textBoxCiudad.Font = new Font("Segoe UI", 10F);
            this.textBoxCiudad.BorderStyle = BorderStyle.FixedSingle;
            yPosition += spacing;

            // Departamento y País en la misma fila
            this.labelDepartamento.Text = "Departamento";
            this.labelDepartamento.Location = new Point(20, yPosition);
            this.labelDepartamento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.labelDepartamento.ForeColor = Color.FromArgb(52, 73, 94);
            this.labelDepartamento.AutoSize = true;

            this.textBoxDepartamento.Location = new Point(20, yPosition + 22);
            this.textBoxDepartamento.Size = new Size(250, 27);
            this.textBoxDepartamento.Font = new Font("Segoe UI", 10F);
            this.textBoxDepartamento.BorderStyle = BorderStyle.FixedSingle;

            this.labelPais.Text = "País";
            this.labelPais.Location = new Point(290, yPosition);
            this.labelPais.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.labelPais.ForeColor = Color.FromArgb(52, 73, 94);
            this.labelPais.AutoSize = true;

            this.textBoxPais.Location = new Point(290, yPosition + 22);
            this.textBoxPais.Size = new Size(250, 27);
            this.textBoxPais.Font = new Font("Segoe UI", 10F);
            this.textBoxPais.BorderStyle = BorderStyle.FixedSingle;

            this.panelContent.Controls.AddRange(new Control[] {
                this.labelNombre, this.textBoxNombre,
                this.labelCodigo, this.numericUpDownCodigo,
                this.labelDireccion, this.textBoxDireccion,
                this.labelTelefono, this.textBoxTelefono,
                this.labelCiudad, this.textBoxCiudad,
                this.labelDepartamento, this.textBoxDepartamento,
                this.labelPais, this.textBoxPais
            });

            // Panel Footer
            this.panelFooter.Dock = DockStyle.Bottom;
            this.panelFooter.Height = 70;
            this.panelFooter.BackColor = Color.White;

            // Botones
            this.buttonGuardar.Text = "Guardar";
            this.buttonGuardar.Location = new Point(330, 15);
            this.buttonGuardar.Size = new Size(120, 40);
            this.buttonGuardar.BackColor = Color.FromArgb(227, 30, 36); // Rojo
            this.buttonGuardar.ForeColor = Color.White;
            this.buttonGuardar.FlatStyle = FlatStyle.Flat;
            this.buttonGuardar.FlatAppearance.BorderSize = 0;
            this.buttonGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonGuardar.Cursor = Cursors.Hand;
            this.buttonGuardar.Click += ButtonGuardar_Click;
            this.buttonGuardar.MouseEnter += (s, e) => buttonGuardar.BackColor = Color.FromArgb(200, 25, 30);
            this.buttonGuardar.MouseLeave += (s, e) => buttonGuardar.BackColor = Color.FromArgb(227, 30, 36);

            this.buttonCancelar.Text = "Cancelar";
            this.buttonCancelar.Location = new Point(460, 15);
            this.buttonCancelar.Size = new Size(120, 40);
            this.buttonCancelar.BackColor = Color.FromArgb(120, 120, 120); // Gris
            this.buttonCancelar.ForeColor = Color.White;
            this.buttonCancelar.FlatStyle = FlatStyle.Flat;
            this.buttonCancelar.FlatAppearance.BorderSize = 0;
            this.buttonCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonCancelar.Cursor = Cursors.Hand;
            this.buttonCancelar.Click += ButtonCancelar_Click;
            this.buttonCancelar.MouseEnter += (s, e) => buttonCancelar.BackColor = Color.FromArgb(100, 100, 100);
            this.buttonCancelar.MouseLeave += (s, e) => buttonCancelar.BackColor = Color.FromArgb(120, 120, 120);

            this.panelFooter.Controls.Add(this.buttonGuardar);
            this.panelFooter.Controls.Add(this.buttonCancelar);

            // Agregar paneles al form
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFooter);

            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCodigo)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Label labelTitulo;
        private Label labelSubtitulo;
        private Label labelNombre;
        private TextBox textBoxNombre;
        private Label labelCodigo;
        private NumericUpDown numericUpDownCodigo;
        private Label labelDireccion;
        private TextBox textBoxDireccion;
        private Label labelTelefono;
        private TextBox textBoxTelefono;
        private Label labelCiudad;
        private TextBox textBoxCiudad;
        private Label labelDepartamento;
        private TextBox textBoxDepartamento;
        private Label labelPais;
        private TextBox textBoxPais;
        private Button buttonGuardar;
        private Button buttonCancelar;

        private void ConfigureForm()
        {
            labelTitulo.Text = _isEditing ? "EDITAR EMPRESA" : "NUEVA EMPRESA";
        }

        private void LoadEmpresaData()
        {
            if (_isEditing)
            {
                textBoxNombre.Text = _empresa.Nombre;
                numericUpDownCodigo.Value = _empresa.Codigo;
                textBoxDireccion.Text = _empresa.Direccion ?? "";
                textBoxTelefono.Text = _empresa.Telefono ?? "";
                textBoxCiudad.Text = _empresa.Ciudad ?? "";
                textBoxDepartamento.Text = _empresa.Departamento ?? "";
                textBoxPais.Text = _empresa.Pais ?? "";
            }
        }

        private async void ButtonGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                _empresa.Nombre = textBoxNombre.Text.Trim();
                _empresa.Codigo = (int)numericUpDownCodigo.Value;
                _empresa.Direccion = textBoxDireccion.Text.Trim();
                _empresa.Telefono = textBoxTelefono.Text.Trim();
                _empresa.Ciudad = textBoxCiudad.Text.Trim();
                _empresa.Departamento = textBoxDepartamento.Text.Trim();
                _empresa.Pais = textBoxPais.Text.Trim();

                var errors = _empresaController.ValidateEmpresa(_empresa);
                if (errors.Any())
                {
                    MessageBox.Show(string.Join("\n", errors), "Errores de validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool success = _isEditing
                    ? await _empresaController.UpdateEmpresaAsync(_empresa)
                    : await _empresaController.CreateEmpresaAsync(_empresa);

                if (success)
                {
                    MessageBox.Show("Empresa guardada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al guardar. Verifique que el código no esté duplicado.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _empresaController?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
