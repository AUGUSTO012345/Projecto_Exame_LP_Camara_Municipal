namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmLicencas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvLicencas;
        private System.Windows.Forms.ComboBox cmbPedido;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.DateTimePicker dtpEmissao;
        private System.Windows.Forms.DateTimePicker dtpValidade;
        private System.Windows.Forms.Button btnEmitir;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnValidar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIdPedido;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblEmissao;
        private System.Windows.Forms.Label lblValidade;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvLicencas = new DataGridView();
            cmbPedido = new ComboBox();
            txtNumero = new TextBox();
            cmbTipo = new ComboBox();
            dtpEmissao = new DateTimePicker();
            dtpValidade = new DateTimePicker();
            btnEmitir = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnValidar = new Button();
            btnCancelar = new Button();
            lblTitle = new Label();
            lblIdPedido = new Label();
            lblNumero = new Label();
            lblTipo = new Label();
            lblEmissao = new Label();
            lblValidade = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLicencas).BeginInit();
            SuspendLayout();
            // 
            // dgvLicencas
            // 
            dgvLicencas.AllowUserToAddRows = false;
            dgvLicencas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLicencas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLicencas.Location = new Point(25, 250);
            dgvLicencas.Margin = new Padding(4, 4, 4, 4);
            dgvLicencas.Name = "dgvLicencas";
            dgvLicencas.ReadOnly = true;
            dgvLicencas.RowHeadersWidth = 51;
            dgvLicencas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLicencas.Size = new Size(925, 438);
            dgvLicencas.TabIndex = 14;
            dgvLicencas.CellClick += DgvLicencas_CellClick;
            // 
            // cmbPedido
            // 
            cmbPedido.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPedido.Location = new Point(125, 88);
            cmbPedido.Margin = new Padding(4);
            cmbPedido.Name = "cmbPedido";
            cmbPedido.Size = new Size(166, 33);
            cmbPedido.TabIndex = 2;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(446, 88);
            txtNumero.Margin = new Padding(4, 4, 4, 4);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(186, 31);
            txtNumero.TabIndex = 4;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Habitacao", "Comercial", "Industrial" });
            cmbTipo.Location = new Point(764, 88);
            cmbTipo.Margin = new Padding(4, 4, 4, 4);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(186, 33);
            cmbTipo.TabIndex = 6;
            // 
            // dtpEmissao
            // 
            dtpEmissao.Format = DateTimePickerFormat.Short;
            dtpEmissao.Location = new Point(125, 138);
            dtpEmissao.Margin = new Padding(4, 4, 4, 4);
            dtpEmissao.Name = "dtpEmissao";
            dtpEmissao.Size = new Size(166, 31);
            dtpEmissao.TabIndex = 8;
            // 
            // dtpValidade
            // 
            dtpValidade.Format = DateTimePickerFormat.Short;
            dtpValidade.Location = new Point(446, 138);
            dtpValidade.Margin = new Padding(4, 4, 4, 4);
            dtpValidade.Name = "dtpValidade";
            dtpValidade.Size = new Size(186, 31);
            dtpValidade.TabIndex = 10;
            // 
            // btnEmitir
            // 
            btnEmitir.Location = new Point(25, 188);
            btnEmitir.Margin = new Padding(4);
            btnEmitir.Name = "btnEmitir";
            btnEmitir.Size = new Size(150, 38);
            btnEmitir.TabIndex = 11;
            btnEmitir.Text = "Emitir";
            btnEmitir.Click += BtnEmitir_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(185, 188);
            btnActualizar.Margin = new Padding(4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 38);
            btnActualizar.TabIndex = 12;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(345, 188);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 38);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnValidar
            // 
            btnValidar.Location = new Point(505, 188);
            btnValidar.Margin = new Padding(4);
            btnValidar.Name = "btnValidar";
            btnValidar.Size = new Size(150, 38);
            btnValidar.TabIndex = 14;
            btnValidar.Text = "Validar";
            btnValidar.Click += BtnValidar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(665, 188);
            btnCancelar.Margin = new Padding(4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(150, 38);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(171, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Emissão de Licenças";
            // 
            // lblIdPedido
            // 
            lblIdPedido.Location = new Point(25, 88);
            lblIdPedido.Margin = new Padding(4, 0, 4, 0);
            lblIdPedido.Name = "lblIdPedido";
            lblIdPedido.Size = new Size(98, 31);
            lblIdPedido.TabIndex = 1;
            lblIdPedido.Text = "ID Pedido:";
            // 
            // lblNumero
            // 
            lblNumero.Location = new Point(338, 88);
            lblNumero.Margin = new Padding(4, 0, 4, 0);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(100, 31);
            lblNumero.TabIndex = 3;
            lblNumero.Text = "Nº Licença:";
            // 
            // lblTipo
            // 
            lblTipo.Location = new Point(697, 88);
            lblTipo.Margin = new Padding(4, 0, 4, 0);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(75, 31);
            lblTipo.TabIndex = 5;
            lblTipo.Text = "Tipo:";
            // 
            // lblEmissao
            // 
            lblEmissao.Location = new Point(25, 138);
            lblEmissao.Margin = new Padding(4, 0, 4, 0);
            lblEmissao.Name = "lblEmissao";
            lblEmissao.Size = new Size(92, 31);
            lblEmissao.TabIndex = 7;
            lblEmissao.Text = "Emissão:";
            // 
            // lblValidade
            // 
            lblValidade.Location = new Point(338, 138);
            lblValidade.Margin = new Padding(4, 0, 4, 0);
            lblValidade.Name = "lblValidade";
            lblValidade.Size = new Size(88, 31);
            lblValidade.TabIndex = 9;
            lblValidade.Text = "Validade:";
            // 
            // FrmLicencas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 750);
            Controls.Add(dgvLicencas);
            Controls.Add(btnCancelar);
            Controls.Add(btnValidar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEmitir);
            Controls.Add(dtpValidade);
            Controls.Add(lblValidade);
            Controls.Add(dtpEmissao);
            Controls.Add(lblEmissao);
            Controls.Add(cmbTipo);
            Controls.Add(lblTipo);
            Controls.Add(txtNumero);
            Controls.Add(lblNumero);
            Controls.Add(cmbPedido);
            Controls.Add(lblIdPedido);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmLicencas";
            Text = "Gestão de Licenças";
            ((System.ComponentModel.ISupportInitialize)dgvLicencas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
