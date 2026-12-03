namespace VetControl
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitulo = new Label();
            txtNombre = new TextBox();
            Nombre = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtEdad = new TextBox();
            txtPeso = new TextBox();
            txtSexo = new TextBox();
            lblEtapa = new Label();
            lblMeses = new Label();
            lblCosto = new Label();
            lblMensaje = new Label();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            btnColor = new Button();
            btnSalir = new Button();
            cmsLista = new ContextMenuStrip(components);
            eliminarToolStripMenuItem = new ToolStripMenuItem();
            limpiarListaToolStripMenuItem = new ToolStripMenuItem();
            lblTotal = new Label();
            colorDialog1 = new ColorDialog();
            lstServicios = new ListBox();
            lblServicios = new Label();
            errorProvider1 = new ErrorProvider(components);
            dgvMascotas = new DataGridView();
            pnlEncabezado = new Panel();
            lblFecha = new Label();
            lblSubtitulo = new Label();
            pnlDatos = new Panel();
            cboEspecie = new ComboBox();
            lblDatosTitulo = new Label();
            pnlInformacion = new Panel();
            lblInfoTitulo = new Label();
            pnlResumen = new Panel();
            lblResumen = new Label();
            lblResumenIngresos = new Label();
            lblResumenGatos = new Label();
            lblResumenPerros = new Label();
            lblTituloResumen = new Label();
            btnFicha = new Button();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnMostrarTodas = new Button();
            lblBuscarMascota = new Label();
            btnGuardarCambios = new Button();
            cmsLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            pnlEncabezado.SuspendLayout();
            pnlDatos.SuspendLayout();
            pnlInformacion.SuspendLayout();
            pnlResumen.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.DeepPink;
            lblTitulo.Location = new Point(15, 9);
            lblTitulo.Margin = new Padding(6, 0, 6, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(164, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "VetControl";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(4, 100);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(135, 35);
            txtNombre.TabIndex = 1;
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nombre.Location = new Point(23, 58);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(94, 30);
            Nombre.TabIndex = 2;
            Nombre.Text = "Nombre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(193, 58);
            label1.Name = "label1";
            label1.Size = new Size(87, 30);
            label1.TabIndex = 3;
            label1.Text = "Especie:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(36, 150);
            label2.Name = "label2";
            label2.Size = new Size(64, 30);
            label2.TabIndex = 5;
            label2.Text = "Edad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(219, 138);
            label3.Name = "label3";
            label3.Size = new Size(61, 30);
            label3.TabIndex = 6;
            label3.Text = "Peso:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(36, 264);
            label4.Name = "label4";
            label4.Size = new Size(62, 30);
            label4.TabIndex = 7;
            label4.Text = "Sexo:";
            // 
            // txtEdad
            // 
            txtEdad.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEdad.Location = new Point(4, 209);
            txtEdad.MaxLength = 2;
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(135, 35);
            txtEdad.TabIndex = 8;
            txtEdad.KeyPress += txtEdad_KeyPress;
            // 
            // txtPeso
            // 
            txtPeso.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPeso.Location = new Point(178, 175);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(135, 35);
            txtPeso.TabIndex = 9;
            // 
            // txtSexo
            // 
            txtSexo.CharacterCasing = CharacterCasing.Upper;
            txtSexo.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSexo.Location = new Point(4, 313);
            txtSexo.MaxLength = 1;
            txtSexo.Name = "txtSexo";
            txtSexo.Size = new Size(135, 35);
            txtSexo.TabIndex = 10;
            // 
            // lblEtapa
            // 
            lblEtapa.BorderStyle = BorderStyle.FixedSingle;
            lblEtapa.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEtapa.Location = new Point(3, 22);
            lblEtapa.Name = "lblEtapa";
            lblEtapa.Size = new Size(322, 38);
            lblEtapa.TabIndex = 15;
            lblEtapa.Text = "-";
            // 
            // lblMeses
            // 
            lblMeses.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMeses.Location = new Point(4, 172);
            lblMeses.Name = "lblMeses";
            lblMeses.Size = new Size(250, 30);
            lblMeses.TabIndex = 16;
            lblMeses.TextAlign = ContentAlignment.MiddleLeft;
            lblMeses.Click += lblMeses_Click;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCosto.Location = new Point(3, 56);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(0, 30);
            lblCosto.TabIndex = 17;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(562, 41);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(0, 30);
            lblMensaje.TabIndex = 18;
            lblMensaje.Click += lblMensaje_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(255, 192, 255);
            btnAgregar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.DeepPink;
            btnAgregar.Location = new Point(407, 484);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(115, 42);
            btnAgregar.TabIndex = 19;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(255, 192, 255);
            btnLimpiar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.DeepPink;
            btnLimpiar.Location = new Point(783, 483);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(116, 42);
            btnLimpiar.TabIndex = 20;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnColor
            // 
            btnColor.BackColor = Color.FromArgb(255, 192, 255);
            btnColor.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnColor.ForeColor = Color.DeepPink;
            btnColor.Location = new Point(963, 483);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(103, 43);
            btnColor.TabIndex = 21;
            btnColor.Text = "Color";
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 192, 255);
            btnSalir.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.DeepPink;
            btnSalir.Location = new Point(1140, 484);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(118, 42);
            btnSalir.TabIndex = 22;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // cmsLista
            // 
            cmsLista.Items.AddRange(new ToolStripItem[] { eliminarToolStripMenuItem, limpiarListaToolStripMenuItem });
            cmsLista.Name = "cmsLista";
            cmsLista.Size = new Size(139, 48);
            cmsLista.Opening += cmsLista_Opening;
            // 
            // eliminarToolStripMenuItem
            // 
            eliminarToolStripMenuItem.Name = "eliminarToolStripMenuItem";
            eliminarToolStripMenuItem.Size = new Size(138, 22);
            eliminarToolStripMenuItem.Text = "Eliminar";
            eliminarToolStripMenuItem.Click += eliminarToolStripMenuItem_Click;
            // 
            // limpiarListaToolStripMenuItem
            // 
            limpiarListaToolStripMenuItem.Name = "limpiarListaToolStripMenuItem";
            limpiarListaToolStripMenuItem.Size = new Size(138, 22);
            limpiarListaToolStripMenuItem.Text = "Limpiar lista";
            limpiarListaToolStripMenuItem.Click += limpiarListaToolStripMenuItem_Click;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.MediumVioletRed;
            lblTotal.Location = new Point(30, 58);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(78, 17);
            lblTotal.TabIndex = 24;
            lblTotal.Text = "Mascotas: 0";
            lblTotal.Click += lblTotal_Click;
            // 
            // lstServicios
            // 
            lstServicios.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstServicios.FormattingEnabled = true;
            lstServicios.Items.AddRange(new object[] { "Consulta general", "Vacunación", "Desparasitación", "Baño" });
            lstServicios.Location = new Point(161, 253);
            lstServicios.Name = "lstServicios";
            lstServicios.Size = new Size(164, 124);
            lstServicios.TabIndex = 25;
            // 
            // lblServicios
            // 
            lblServicios.AutoSize = true;
            lblServicios.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblServicios.Location = new Point(161, 223);
            lblServicios.Name = "lblServicios";
            lblServicios.Size = new Size(165, 21);
            lblServicios.TabIndex = 26;
            lblServicios.Text = "Seleccione un servicio:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // dgvMascotas
            // 
            dgvMascotas.AllowUserToAddRows = false;
            dgvMascotas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMascotas.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgvMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMascotas.Location = new Point(347, 173);
            dgvMascotas.MultiSelect = false;
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.ReadOnly = true;
            dgvMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotas.Size = new Size(995, 266);
            dgvMascotas.TabIndex = 27;
            dgvMascotas.CellClick += dgvMascotas_CellContentClick;
            dgvMascotas.CellContentClick += dgvMascotas_CellContentClick;
            dgvMascotas.CellDoubleClick += dgvMascotas_CellDoubleClick;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(255, 192, 255);
            pnlEncabezado.Controls.Add(lblFecha);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblMensaje);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1342, 77);
            pnlEncabezado.TabIndex = 28;
            pnlEncabezado.Paint += pnlEncabezado_Paint;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = Color.DeepPink;
            lblFecha.Location = new Point(1002, 29);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(134, 30);
            lblFecha.TabIndex = 19;
            lblFecha.Text = "Fecha actual";
            lblFecha.Click += lblFecha_Click;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.MediumVioletRed;
            lblSubtitulo.Location = new Point(56, 49);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(225, 20);
            lblSubtitulo.TabIndex = 0;
            lblSubtitulo.Text = "Registro y control de mascotas";
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.LavenderBlush;
            pnlDatos.BorderStyle = BorderStyle.FixedSingle;
            pnlDatos.Controls.Add(cboEspecie);
            pnlDatos.Controls.Add(lblDatosTitulo);
            pnlDatos.Controls.Add(Nombre);
            pnlDatos.Controls.Add(txtNombre);
            pnlDatos.Controls.Add(lblServicios);
            pnlDatos.Controls.Add(label1);
            pnlDatos.Controls.Add(lstServicios);
            pnlDatos.Controls.Add(label2);
            pnlDatos.Controls.Add(txtEdad);
            pnlDatos.Controls.Add(label3);
            pnlDatos.Controls.Add(txtPeso);
            pnlDatos.Controls.Add(txtSexo);
            pnlDatos.Controls.Add(label4);
            pnlDatos.Location = new Point(0, 72);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(350, 385);
            pnlDatos.TabIndex = 29;
            pnlDatos.Paint += pnlDatos_Paint;
            // 
            // cboEspecie
            // 
            cboEspecie.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEspecie.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboEspecie.FormattingEnabled = true;
            cboEspecie.Location = new Point(178, 100);
            cboEspecie.Name = "cboEspecie";
            cboEspecie.Size = new Size(135, 38);
            cboEspecie.TabIndex = 28;
            cboEspecie.SelectedIndexChanged += cboEspecie_SelectedIndexChanged;
            // 
            // lblDatosTitulo
            // 
            lblDatosTitulo.AutoSize = true;
            lblDatosTitulo.BackColor = Color.Transparent;
            lblDatosTitulo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDatosTitulo.ForeColor = Color.DeepPink;
            lblDatosTitulo.Location = new Point(79, 25);
            lblDatosTitulo.Name = "lblDatosTitulo";
            lblDatosTitulo.Size = new Size(156, 17);
            lblDatosTitulo.TabIndex = 27;
            lblDatosTitulo.Text = "DATOS DE LA MASCOTA";
            // 
            // pnlInformacion
            // 
            pnlInformacion.BackColor = Color.MistyRose;
            pnlInformacion.BorderStyle = BorderStyle.FixedSingle;
            pnlInformacion.Controls.Add(lblInfoTitulo);
            pnlInformacion.Controls.Add(lblEtapa);
            pnlInformacion.Controls.Add(lblMeses);
            pnlInformacion.Controls.Add(lblCosto);
            pnlInformacion.Location = new Point(0, 456);
            pnlInformacion.Name = "pnlInformacion";
            pnlInformacion.Size = new Size(350, 236);
            pnlInformacion.TabIndex = 30;
            // 
            // lblInfoTitulo
            // 
            lblInfoTitulo.AutoSize = true;
            lblInfoTitulo.BackColor = Color.Transparent;
            lblInfoTitulo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInfoTitulo.ForeColor = Color.DeepPink;
            lblInfoTitulo.Location = new Point(3, 5);
            lblInfoTitulo.Name = "lblInfoTitulo";
            lblInfoTitulo.Size = new Size(206, 17);
            lblInfoTitulo.TabIndex = 16;
            lblInfoTitulo.Text = "\tINFORMACIÓN DE LA MASCOTA";
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.MistyRose;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblResumen);
            pnlResumen.Controls.Add(lblResumenIngresos);
            pnlResumen.Controls.Add(lblResumenGatos);
            pnlResumen.Controls.Add(lblResumenPerros);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblTituloResumen);
            pnlResumen.Location = new Point(625, 532);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(350, 160);
            pnlResumen.TabIndex = 31;
            // 
            // lblResumen
            // 
            lblResumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResumen.ForeColor = Color.MediumVioletRed;
            lblResumen.Location = new Point(50, 96);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(223, 17);
            lblResumen.TabIndex = 32;
            lblResumen.Text = "Cachorros: 0 · Adultos: 0 · Seniors: 0 ";
            lblResumen.Click += lblResumen_Click;
            // 
            // lblResumenIngresos
            // 
            lblResumenIngresos.AutoSize = true;
            lblResumenIngresos.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResumenIngresos.ForeColor = Color.MediumVioletRed;
            lblResumenIngresos.Location = new Point(124, 129);
            lblResumenIngresos.Name = "lblResumenIngresos";
            lblResumenIngresos.Size = new Size(79, 17);
            lblResumenIngresos.TabIndex = 4;
            lblResumenIngresos.Text = "Ingresos: ₡0";
            // 
            // lblResumenGatos
            // 
            lblResumenGatos.AutoSize = true;
            lblResumenGatos.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResumenGatos.ForeColor = Color.MediumVioletRed;
            lblResumenGatos.Location = new Point(247, 58);
            lblResumenGatos.Name = "lblResumenGatos";
            lblResumenGatos.Size = new Size(56, 17);
            lblResumenGatos.TabIndex = 3;
            lblResumenGatos.Text = "Gatos: 0";
            // 
            // lblResumenPerros
            // 
            lblResumenPerros.AutoSize = true;
            lblResumenPerros.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResumenPerros.ForeColor = Color.MediumVioletRed;
            lblResumenPerros.Location = new Point(143, 58);
            lblResumenPerros.Name = "lblResumenPerros";
            lblResumenPerros.Size = new Size(60, 17);
            lblResumenPerros.TabIndex = 2;
            lblResumenPerros.Text = "Perros: 0";
            lblResumenPerros.Click += lblResumenPerros_Click;
            // 
            // lblTituloResumen
            // 
            lblTituloResumen.AutoSize = true;
            lblTituloResumen.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloResumen.ForeColor = Color.DeepPink;
            lblTituloResumen.Location = new Point(100, 13);
            lblTituloResumen.Name = "lblTituloResumen";
            lblTituloResumen.Size = new Size(162, 21);
            lblTituloResumen.TabIndex = 0;
            lblTituloResumen.Text = "RESUMEN GENERAL";
            // 
            // btnFicha
            // 
            btnFicha.BackColor = Color.FromArgb(255, 192, 255);
            btnFicha.BackgroundImageLayout = ImageLayout.None;
            btnFicha.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFicha.ForeColor = Color.DeepPink;
            btnFicha.Location = new Point(595, 484);
            btnFicha.Name = "btnFicha";
            btnFicha.Size = new Size(110, 41);
            btnFicha.TabIndex = 32;
            btnFicha.Text = "Ver ficha";
            btnFicha.UseVisualStyleBackColor = false;
            btnFicha.Click += btnFicha_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(366, 126);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(393, 35);
            txtBuscar.TabIndex = 29;
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(781, 121);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(118, 40);
            btnBuscar.TabIndex = 33;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnMostrarTodas
            // 
            btnMostrarTodas.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMostrarTodas.Location = new Point(923, 121);
            btnMostrarTodas.Name = "btnMostrarTodas";
            btnMostrarTodas.Size = new Size(160, 40);
            btnMostrarTodas.TabIndex = 34;
            btnMostrarTodas.Text = "Mostrar todas";
            btnMostrarTodas.UseVisualStyleBackColor = true;
            btnMostrarTodas.Click += btnMostrarTodas_Click;
            // 
            // lblBuscarMascota
            // 
            lblBuscarMascota.AutoSize = true;
            lblBuscarMascota.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscarMascota.ForeColor = Color.DeepPink;
            lblBuscarMascota.Location = new Point(366, 85);
            lblBuscarMascota.Name = "lblBuscarMascota";
            lblBuscarMascota.Size = new Size(168, 30);
            lblBuscarMascota.TabIndex = 35;
            lblBuscarMascota.Text = "Buscar Mascotas";
            // 
            // btnGuardarCambios
            // 
            btnGuardarCambios.BackColor = Color.FromArgb(255, 192, 255);
            btnGuardarCambios.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardarCambios.ForeColor = Color.DeepPink;
            btnGuardarCambios.Location = new Point(378, 546);
            btnGuardarCambios.Name = "btnGuardarCambios";
            btnGuardarCambios.Size = new Size(184, 43);
            btnGuardarCambios.TabIndex = 36;
            btnGuardarCambios.Text = "Guardar cambios";
            btnGuardarCambios.UseVisualStyleBackColor = false;
            btnGuardarCambios.Click += btnGuardarCambios_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(1342, 679);
            Controls.Add(btnGuardarCambios);
            Controls.Add(lblBuscarMascota);
            Controls.Add(btnMostrarTodas);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnFicha);
            Controls.Add(pnlResumen);
            Controls.Add(pnlEncabezado);
            Controls.Add(btnSalir);
            Controls.Add(btnColor);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAgregar);
            Controls.Add(pnlInformacion);
            Controls.Add(pnlDatos);
            Controls.Add(dgvMascotas);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(6);
            MinimumSize = new Size(1358, 718);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            cmsLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            pnlInformacion.ResumeLayout(false);
            pnlInformacion.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private TextBox txtNombre;
        private Label Nombre;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtEdad;
        private TextBox txtPeso;
        private TextBox txtSexo;
        private Label lblEtapa;
        private Label lblMeses;
        private Label lblCosto;
        private Label lblMensaje;
        private Button btnAgregar;
        private Button btnLimpiar;
        private Button btnColor;
        private Button btnSalir;
        private Label lblTotal;
        private ContextMenuStrip cmsLista;
        private ToolStripMenuItem eliminarToolStripMenuItem;
        private ToolStripMenuItem limpiarListaToolStripMenuItem;
        private ColorDialog colorDialog1;
        private ListBox lstServicios;
        private Label lblServicios;
        private ErrorProvider errorProvider1;
        private DataGridView dgvMascotas;
        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Panel pnlDatos;
        private Label lblDatosTitulo;
        private Panel pnlInformacion;
        private Label lblInfoTitulo;
        private Panel pnlResumen;
        private Label lblTituloResumen;
        private Label lblResumenIngresos;
        private Label lblResumenGatos;
        private Label lblResumenPerros;
        private Label lblResumen;
        private Label lblFecha;
        private Button btnFicha;
        private ComboBox cboEspecie;
        private TextBox txtBuscar;
        private Button btnMostrarTodas;
        private Button btnBuscar;
        private Label lblBuscarMascota;
        private Button btnGuardarCambios;
    }
}
