namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmMunicipes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvMunicipes;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtNIF;
        private System.Windows.Forms.TextBox txtMorada;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblNIF;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblMorada;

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
            dgvMunicipes = new DataGridView();
            txtNome = new TextBox();
            txtNIF = new TextBox();
            txtMorada = new TextBox();
            txtTelefone = new TextBox();
            txtEmail = new TextBox();
            btnSalvar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            lblTitle = new Label();
            lblNome = new Label();
            lblNIF = new Label();
            lblTelefone = new Label();
            lblEmail = new Label();
            lblMorada = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMunicipes).BeginInit();
            SuspendLayout();
            // 
            // dgvMunicipes
            // 
            dgvMunicipes.AllowUserToOrderColumns = true;
            dgvMunicipes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMunicipes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMunicipes.Location = new Point(25, 300);
            dgvMunicipes.Margin = new Padding(4);
            dgvMunicipes.Name = "dgvMunicipes";
            dgvMunicipes.RowHeadersWidth = 51;
            dgvMunicipes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMunicipes.Size = new Size(1143, 495);
            dgvMunicipes.TabIndex = 14;
            dgvMunicipes.CellClick += DgvMunicipes_CellClick;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(125, 88);
            txtNome.Margin = new Padding(4);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(312, 31);
            txtNome.TabIndex = 2;
            // 
            // txtNIF
            // 
            txtNIF.Location = new Point(562, 88);
            txtNIF.Margin = new Padding(4);
            txtNIF.Name = "txtNIF";
            txtNIF.Size = new Size(312, 31);
            txtNIF.TabIndex = 4;
            // 
            // txtMorada
            // 
            txtMorada.Location = new Point(125, 188);
            txtMorada.Margin = new Padding(4);
            txtMorada.Name = "txtMorada";
            txtMorada.Size = new Size(749, 31);
            txtMorada.TabIndex = 10;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(125, 138);
            txtTelefone.Margin = new Padding(4);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(312, 31);
            txtTelefone.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(562, 138);
            txtEmail.Margin = new Padding(4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(312, 31);
            txtEmail.TabIndex = 8;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(125, 238);
            btnSalvar.Margin = new Padding(4);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(204, 38);
            btnSalvar.TabIndex = 11;
            btnSalvar.Text = "Salvar";
            btnSalvar.Click += BtnSalvar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(653, 238);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(221, 38);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(383, 238);
            btnActualizar.Margin = new Padding(4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(221, 38);
            btnActualizar.TabIndex = 12;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(92, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Municípes";
            // 
            // lblNome
            // 
            lblNome.Location = new Point(25, 88);
            lblNome.Margin = new Padding(4, 0, 4, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(73, 31);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome:";
            // 
            // lblNIF
            // 
            lblNIF.Location = new Point(487, 88);
            lblNIF.Margin = new Padding(4, 0, 4, 0);
            lblNIF.Name = "lblNIF";
            lblNIF.Size = new Size(46, 31);
            lblNIF.TabIndex = 3;
            lblNIF.Text = "NIF:";
            // 
            // lblTelefone
            // 
            lblTelefone.Location = new Point(25, 138);
            lblTelefone.Margin = new Padding(4, 0, 4, 0);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(92, 31);
            lblTelefone.TabIndex = 5;
            lblTelefone.Text = "Telefone:";
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(485, 141);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(69, 31);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email:";
            // 
            // lblMorada
            // 
            lblMorada.Location = new Point(25, 188);
            lblMorada.Margin = new Padding(4, 0, 4, 0);
            lblMorada.Name = "lblMorada";
            lblMorada.Size = new Size(92, 31);
            lblMorada.TabIndex = 9;
            lblMorada.Text = "Morada:";
            // 
            // FrmMunicipes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1198, 833);
            Controls.Add(dgvMunicipes);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnSalvar);
            Controls.Add(txtMorada);
            Controls.Add(lblMorada);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelefone);
            Controls.Add(lblTelefone);
            Controls.Add(txtNIF);
            Controls.Add(lblNIF);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(lblTitle);
            Margin = new Padding(4);
            Name = "FrmMunicipes";
            Text = "Gestão de Municípes";
            ((System.ComponentModel.ISupportInitialize)dgvMunicipes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
