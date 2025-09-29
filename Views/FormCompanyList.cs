using System.Data;
using PesajeInteligente.Controllers;
using PesajeInteligente.Models;
namespace PesajeInteligente.Views
{
    public class FormCompanyList : Form
    {
        private EmpresaController _empresaController;
        private List<Empresa> _empresas;
        private Panel panelHeader;
        private Panel panelFooter;

        public FormCompanyList()
        {
            InitializeComponent();
            _empresaController = new EmpresaController();
            ConfigureDataGridView();
            this.Load += FormCompanyList_Load;
            this.Icon = new Icon("pesaje.ico");
        }

        private void InitializeComponent()
        {
            this.dataGridViewEmpresas = new DataGridView();
            this.textBoxFiltro = new TextBox();
            this.buttonAnadir = new Button();
            this.buttonEditar = new Button();
            this.buttonEliminar = new Button();
            this.labelFiltro = new Label();
            this.panelHeader = new Panel();
            this.panelFooter = new Panel();
            this.labelTitulo = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmpresas)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.Text = "Pesaje Inteligente - Gestión de Empresas";
            this.ClientSize = new System.Drawing.Size(1400, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 245);
            this.Font = new Font("Segoe UI", 9F);

            // Panel Header
            this.panelHeader.BackColor = Color.FromArgb(227, 30, 36); // Rojo Pesaje Inteligente
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 80;

            // Label Título
            this.labelTitulo.Text = "GESTIÓN DE EMPRESAS";
            this.labelTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.labelTitulo.ForeColor = Color.White;
            this.labelTitulo.Location = new Point(20, 15);
            this.labelTitulo.AutoSize = true;

            // Label Filtro
            this.labelFiltro.Text = "Buscar empresa:";
            this.labelFiltro.Location = new Point(530, 48);
            this.labelFiltro.ForeColor = Color.White;
            this.labelFiltro.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.labelFiltro.AutoSize = true;

            // TextBox Filtro
            this.textBoxFiltro.Location = new Point(680, 45);
            this.textBoxFiltro.Size = new Size(400, 30);
            this.textBoxFiltro.Font = new Font("Segoe UI", 11F);
            this.textBoxFiltro.BackColor = Color.White;
            this.textBoxFiltro.ForeColor = Color.Black;
            this.textBoxFiltro.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxFiltro.TextChanged += TextBoxFiltro_TextChanged;

            this.panelHeader.Controls.Add(this.labelTitulo);
            this.panelHeader.Controls.Add(this.labelFiltro);
            this.panelHeader.Controls.Add(this.textBoxFiltro);

            // DataGridView
            this.dataGridViewEmpresas.Location = new Point(20, 100);
            this.dataGridViewEmpresas.Size = new Size(1360, 510);
            this.dataGridViewEmpresas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewEmpresas.MultiSelect = true;
            this.dataGridViewEmpresas.AllowUserToAddRows = false;
            this.dataGridViewEmpresas.ReadOnly = true;
            this.dataGridViewEmpresas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewEmpresas.BackgroundColor = Color.White;
            this.dataGridViewEmpresas.BorderStyle = BorderStyle.None;
            this.dataGridViewEmpresas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 26, 26); // Negro
            this.dataGridViewEmpresas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dataGridViewEmpresas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.dataGridViewEmpresas.ColumnHeadersHeight = 35;
            this.dataGridViewEmpresas.EnableHeadersVisualStyles = false;
            this.dataGridViewEmpresas.RowTemplate.Height = 30;
            this.dataGridViewEmpresas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            this.dataGridViewEmpresas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 30, 36); // Rojo
            this.dataGridViewEmpresas.DefaultCellStyle.SelectionForeColor = Color.White;
            this.dataGridViewEmpresas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridViewEmpresas.GridColor = Color.FromArgb(220, 220, 220);

            // Panel Footer
            this.panelFooter.BackColor = Color.White;
            this.panelFooter.Dock = DockStyle.Bottom;
            this.panelFooter.Height = 70;
            this.panelFooter.Padding = new Padding(20, 15, 20, 15);

            // Botones
            this.buttonAnadir.Text = "Añadir";
            this.buttonAnadir.Location = new Point(20, 15);
            this.buttonAnadir.Size = new Size(130, 40);
            this.buttonAnadir.BackColor = Color.FromArgb(227, 30, 36); // Rojo
            this.buttonAnadir.ForeColor = Color.White;
            this.buttonAnadir.FlatStyle = FlatStyle.Flat;
            this.buttonAnadir.FlatAppearance.BorderSize = 0;
            this.buttonAnadir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonAnadir.Cursor = Cursors.Hand;
            this.buttonAnadir.Click += ButtonAnadir_Click;
            this.buttonAnadir.MouseEnter += (s, e) => buttonAnadir.BackColor = Color.FromArgb(200, 25, 30);
            this.buttonAnadir.MouseLeave += (s, e) => buttonAnadir.BackColor = Color.FromArgb(227, 30, 36);

            this.buttonEditar.Text = "Editar";
            this.buttonEditar.Location = new Point(165, 15);
            this.buttonEditar.Size = new Size(130, 40);
            this.buttonEditar.BackColor = Color.FromArgb(26, 26, 26); // Negro
            this.buttonEditar.ForeColor = Color.White;
            this.buttonEditar.FlatStyle = FlatStyle.Flat;
            this.buttonEditar.FlatAppearance.BorderSize = 0;
            this.buttonEditar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonEditar.Cursor = Cursors.Hand;
            this.buttonEditar.Click += ButtonEditar_Click;
            this.buttonEditar.MouseEnter += (s, e) => buttonEditar.BackColor = Color.FromArgb(50, 50, 50);
            this.buttonEditar.MouseLeave += (s, e) => buttonEditar.BackColor = Color.FromArgb(26, 26, 26);

            this.buttonEliminar.Text = "Eliminar";
            this.buttonEliminar.Location = new Point(310, 15);
            this.buttonEliminar.Size = new Size(130, 40);
            this.buttonEliminar.BackColor = Color.FromArgb(120, 120, 120); // Gris
            this.buttonEliminar.ForeColor = Color.White;
            this.buttonEliminar.FlatStyle = FlatStyle.Flat;
            this.buttonEliminar.FlatAppearance.BorderSize = 0;
            this.buttonEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.buttonEliminar.Cursor = Cursors.Hand;
            this.buttonEliminar.Click += ButtonEliminar_Click;
            this.buttonEliminar.MouseEnter += (s, e) => buttonEliminar.BackColor = Color.FromArgb(100, 100, 100);
            this.buttonEliminar.MouseLeave += (s, e) => buttonEliminar.BackColor = Color.FromArgb(120, 120, 120);

            this.panelFooter.Controls.Add(this.buttonAnadir);
            this.panelFooter.Controls.Add(this.buttonEditar);
            this.panelFooter.Controls.Add(this.buttonEliminar);

            // Agregar controles al form
            this.Controls.Add(this.dataGridViewEmpresas);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFooter);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmpresas)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private DataGridView dataGridViewEmpresas;
        private TextBox textBoxFiltro;
        private Button buttonAnadir;
        private Button buttonEditar;
        private Button buttonEliminar;
        private Label labelFiltro;
        private Label labelTitulo;

        private void ConfigureDataGridView()
        {
            dataGridViewEmpresas.AutoGenerateColumns = false;

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "NOMBRE",
                DataPropertyName = "Nombre",
                FillWeight = 15
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Codigo",
                HeaderText = "CÓDIGO",
                DataPropertyName = "Codigo",
                FillWeight = 8
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Direccion",
                HeaderText = "DIRECCIÓN",
                DataPropertyName = "Direccion",
                FillWeight = 20
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telefono",
                HeaderText = "TELÉFONO",
                DataPropertyName = "Telefono",
                FillWeight = 10
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ciudad",
                HeaderText = "CIUDAD",
                DataPropertyName = "Ciudad",
                FillWeight = 12
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Departamento",
                HeaderText = "DEPARTAMENTO",
                DataPropertyName = "Departamento",
                FillWeight = 15
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pais",
                HeaderText = "PAÍS",
                DataPropertyName = "Pais",
                FillWeight = 10
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FechaCreacion",
                HeaderText = "FECHA CREACIÓN",
                DataPropertyName = "FechaCreacion",
                FillWeight = 17,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });

            dataGridViewEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FechaUltimaModificacion",
                HeaderText = "ÚLTIMA MODIFICACIÓN",
                DataPropertyName = "FechaUltimaModificacion",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
        }

        private async void FormCompanyList_Load(object sender, EventArgs e)
        {
            await LoadEmpresas();
        }

        private async Task LoadEmpresas(string filtro = "")
        {
            try
            {
                _empresas = await _empresaController.GetEmpresasByNombreAsync(filtro);
                dataGridViewEmpresas.DataSource = _empresas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empresas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void TextBoxFiltro_TextChanged(object sender, EventArgs e)
        {
            await LoadEmpresas(textBoxFiltro.Text);
        }

        private void ButtonAnadir_Click(object sender, EventArgs e)
        {
            var formEditor = new FormCompanyEditor();
            if (formEditor.ShowDialog() == DialogResult.OK)
            {
                _ = LoadEmpresas(textBoxFiltro.Text);
            }
        }

        private void ButtonEditar_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmpresas.SelectedRows.Count != 1)
            {
                MessageBox.Show("Debe seleccionar exactamente una empresa para editar.",
                    "Selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var empresaSeleccionada = (Empresa)dataGridViewEmpresas.SelectedRows[0].DataBoundItem;
            var formEditor = new FormCompanyEditor(empresaSeleccionada);

            if (formEditor.ShowDialog() == DialogResult.OK)
            {
                _ = LoadEmpresas(textBoxFiltro.Text);
            }
        }

        private async void ButtonEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmpresas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar al menos una empresa para eliminar.",
                    "Selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var empresasSeleccionadas = dataGridViewEmpresas.SelectedRows
                .Cast<DataGridViewRow>()
                .Select(row => (Empresa)row.DataBoundItem)
                .ToList();

            var mensaje = empresasSeleccionadas.Count == 1
                ? $"¿Está seguro de eliminar la empresa '{empresasSeleccionadas[0].Nombre}'?"
                : $"¿Está seguro de eliminar {empresasSeleccionadas.Count} empresas seleccionadas?";

            if (MessageBox.Show(mensaje, "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var ids = empresasSeleccionadas.Select(e => e.EmpresaID).ToList();
                var success = await _empresaController.DeleteEmpresasAsync(ids);

                if (success)
                {
                    MessageBox.Show("Empresas eliminadas correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadEmpresas(textBoxFiltro.Text);
                }
                else
                {
                    MessageBox.Show("Error al eliminar las empresas.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _empresaController?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
