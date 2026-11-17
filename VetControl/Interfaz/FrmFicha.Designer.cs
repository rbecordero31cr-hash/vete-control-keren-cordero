namespace VetControl.Interfaz
{
    partial class FrmFicha
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTituloFicha = new Label();
            btnCerrar = new Button();
            lblFicha = new Label();
            btnAlta = new Button();
            SuspendLayout();
            // 
            // lblTituloFicha
            // 
            lblTituloFicha.AutoSize = true;
            lblTituloFicha.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloFicha.ForeColor = Color.DeepPink;
            lblTituloFicha.Location = new Point(188, 29);
            lblTituloFicha.Name = "lblTituloFicha";
            lblTituloFicha.Size = new Size(263, 32);
            lblTituloFicha.TabIndex = 0;
            lblTituloFicha.Text = "FICHA DE LA MASCOTA";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.LightPink;
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Font = new Font("Segoe UI", 10F);
            btnCerrar.Location = new Point(341, 414);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 35);
            btnCerrar.TabIndex = 13;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblFicha
            // 
            lblFicha.Location = new Point(33, 61);
            lblFicha.Name = "lblFicha";
            lblFicha.Size = new Size(550, 350);
            lblFicha.TabIndex = 14;
            lblFicha.Text = "Datos de la mascota";
            lblFicha.Click += lblFicha_Click;
            // 
            // btnAlta
            // 
            btnAlta.BackColor = Color.LightPink;
            btnAlta.DialogResult = DialogResult.Yes;
            btnAlta.Location = new Point(217, 414);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(100, 35);
            btnAlta.TabIndex = 15;
            btnAlta.Text = "Dar de alta";
            btnAlta.UseVisualStyleBackColor = false;
            btnAlta.Click += btnAlta_Click;
            // 
            // FrmFicha
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(634, 461);
            Controls.Add(btnAlta);
            Controls.Add(btnCerrar);
            Controls.Add(lblTituloFicha);
            Controls.Add(lblFicha);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            Name = "FrmFicha";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ficha de la mascota";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloFicha;
        private Button btnCerrar;
        private Label lblFicha;
        private Button btnAlta;
    }
}