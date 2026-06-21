namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmPedidos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvPedidos;
        private System.Windows.Forms.ComboBox cmbMunicipe;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Button btnSubmeter;
        private System.Windows.Forms.Button btnAprovar;
        private System.Windows.Forms.Button btnRejeitar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMunicipe;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;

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
            dgvPedidos = new DataGridView();
            cmbMunicipe = new ComboBox();
            txtDescricao = new TextBox();
            btnSubmeter = new Button();
            btnAprovar = new Button();
            btnRejeitar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            lblTitle = new Label();
            lblMunicipe = new Label();
            lblDescricao = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            SuspendLayout();
            // 
            // dgvPedidos
            // 
            dgvPedidos.AllowUserToAddRows = false;
            dgvPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidos.Location = new Point(25, 275);
            dgvPedidos.Margin = new Padding(4, 4, 4, 4);
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.ReadOnly = true;
            dgvPedidos.RowHeadersWidth = 51;
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.Size = new Size(925, 438);
            dgvPedidos.TabIndex = 8;
            dgvPedidos.CellClick += DgvPedidos_CellClick;
            // 
            // cmbMunicipe
            // 
            cmbMunicipe.DisplayMember = "nome";
            cmbMunicipe.FormattingEnabled = true;
            cmbMunicipe.Location = new Point(125, 88);
            cmbMunicipe.Margin = new Padding(4, 4, 4, 4);
            cmbMunicipe.Name = "cmbMunicipe";
            cmbMunicipe.Size = new Size(312, 33);
            cmbMunicipe.TabIndex = 2;
            cmbMunicipe.ValueMember = "id_municipe";
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(125, 138);
            txtDescricao.Margin = new Padding(4, 4, 4, 4);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(749, 62);
            txtDescricao.TabIndex = 4;
            // 
            // btnSubmeter
            // 
            btnSubmeter.Location = new Point(25, 212);
            btnSubmeter.Margin = new Padding(4);
            btnSubmeter.Name = "btnSubmeter";
            btnSubmeter.Size = new Size(150, 38);
            btnSubmeter.TabIndex = 5;
            btnSubmeter.Text = "Submeter";
            btnSubmeter.Click += BtnSubmeter_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(185, 212);
            btnActualizar.Margin = new Padding(4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 38);
            btnActualizar.TabIndex = 6;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(345, 212);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 38);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnAprovar
            // 
            btnAprovar.Location = new Point(505, 212);
            btnAprovar.Margin = new Padding(4);
            btnAprovar.Name = "btnAprovar";
            btnAprovar.Size = new Size(150, 38);
            btnAprovar.TabIndex = 8;
            btnAprovar.Text = "Aprovar";
            btnAprovar.Click += BtnAprovar_Click;
            // 
            // btnRejeitar
            // 
            btnRejeitar.Location = new Point(665, 212);
            btnRejeitar.Margin = new Padding(4);
            btnRejeitar.Name = "btnRejeitar";
            btnRejeitar.Size = new Size(150, 38);
            btnRejeitar.TabIndex = 9;
            btnRejeitar.Text = "Rejeitar";
            btnRejeitar.Click += BtnRejeitar_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(217, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Pedidos de Licenciamento";
            // 
            // lblMunicipe
            // 
            lblMunicipe.Location = new Point(25, 88);
            lblMunicipe.Margin = new Padding(4, 0, 4, 0);
            lblMunicipe.Name = "lblMunicipe";
            lblMunicipe.Size = new Size(100, 31);
            lblMunicipe.TabIndex = 1;
            lblMunicipe.Text = "Município:";
            // 
            // lblDescricao
            // 
            lblDescricao.Location = new Point(25, 138);
            lblDescricao.Margin = new Padding(4, 0, 4, 0);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(100, 31);
            lblDescricao.TabIndex = 3;
            lblDescricao.Text = "Descrição:";
            // 
            // FrmPedidos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 750);
            Controls.Add(dgvPedidos);
            Controls.Add(btnRejeitar);
            Controls.Add(btnAprovar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnSubmeter);
            Controls.Add(txtDescricao);
            Controls.Add(lblDescricao);
            Controls.Add(cmbMunicipe);
            Controls.Add(lblMunicipe);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmPedidos";
            Text = "Gestão de Pedidos";
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
