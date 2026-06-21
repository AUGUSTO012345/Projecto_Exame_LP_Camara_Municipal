namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmTaxas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTaxas;
        private System.Windows.Forms.ComboBox cmbPedido;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Button btnGerar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnPagar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIdPedido;
        private System.Windows.Forms.Label lblValor;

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
            dgvTaxas = new DataGridView();
            cmbPedido = new ComboBox();
            txtValor = new TextBox();
            btnGerar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnPagar = new Button();
            lblTitle = new Label();
            lblIdPedido = new Label();
            lblValor = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTaxas).BeginInit();
            SuspendLayout();
            // 
            // dgvTaxas
            // 
            dgvTaxas.AllowUserToAddRows = false;
            dgvTaxas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaxas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTaxas.Location = new Point(25, 200);
            dgvTaxas.Margin = new Padding(4, 4, 4, 4);
            dgvTaxas.Name = "dgvTaxas";
            dgvTaxas.ReadOnly = true;
            dgvTaxas.RowHeadersWidth = 51;
            dgvTaxas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaxas.Size = new Size(944, 526);
            dgvTaxas.TabIndex = 7;
            dgvTaxas.CellClick += DgvTaxas_CellClick;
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
            // txtValor
            // 
            txtValor.Location = new Point(380, 88);
            txtValor.Margin = new Padding(4, 4, 4, 4);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(190, 31);
            txtValor.TabIndex = 4;
            txtValor.TextChanged += txtValor_TextChanged;
            // 
            // btnGerar
            // 
            btnGerar.Location = new Point(25, 138);
            btnGerar.Margin = new Padding(4);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(120, 38);
            btnGerar.TabIndex = 5;
            btnGerar.Text = "Gerar Guia";
            btnGerar.Click += BtnGerar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(155, 138);
            btnActualizar.Margin = new Padding(4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(120, 38);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(285, 138);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 38);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnPagar
            // 
            btnPagar.Location = new Point(415, 138);
            btnPagar.Margin = new Padding(4);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(188, 38);
            btnPagar.TabIndex = 6;
            btnPagar.Text = "Registar Pagamento";
            btnPagar.Click += BtnPagar_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(138, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Gestão de Taxas";
            // 
            // lblIdPedido
            // 
            lblIdPedido.Location = new Point(25, 88);
            lblIdPedido.Margin = new Padding(4, 0, 4, 0);
            lblIdPedido.Name = "lblIdPedido";
            lblIdPedido.Size = new Size(100, 31);
            lblIdPedido.TabIndex = 1;
            lblIdPedido.Text = "ID Pedido:";
            // 
            // lblValor
            // 
            lblValor.Location = new Point(275, 88);
            lblValor.Margin = new Padding(4, 0, 4, 0);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(97, 31);
            lblValor.TabIndex = 3;
            lblValor.Text = "Valor (KZ):";
            // 
            // FrmTaxas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 750);
            Controls.Add(dgvTaxas);
            Controls.Add(btnPagar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGerar);
            Controls.Add(txtValor);
            Controls.Add(lblValor);
            Controls.Add(cmbPedido);
            Controls.Add(lblIdPedido);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmTaxas";
            Text = "Gestão de Taxas";
            ((System.ComponentModel.ISupportInitialize)dgvTaxas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
