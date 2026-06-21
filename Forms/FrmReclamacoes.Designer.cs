namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmReclamacoes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvReclamacoes;
        private System.Windows.Forms.ComboBox cmbMunicipe;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.TextBox txtResponsavel;
        private System.Windows.Forms.Button btnRegistar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnResolver;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIdMunicipe;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Label lblResponsavel;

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
            dgvReclamacoes = new DataGridView();
            cmbMunicipe = new ComboBox();
            txtDescricao = new TextBox();
            txtResponsavel = new TextBox();
            btnRegistar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnResolver = new Button();
            lblTitle = new Label();
            lblIdMunicipe = new Label();
            lblDescricao = new Label();
            lblResponsavel = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReclamacoes).BeginInit();
            SuspendLayout();
            // 
            // dgvReclamacoes
            // 
            dgvReclamacoes.AllowUserToAddRows = false;
            dgvReclamacoes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReclamacoes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReclamacoes.Location = new Point(25, 325);
            dgvReclamacoes.Margin = new Padding(4, 4, 4, 4);
            dgvReclamacoes.Name = "dgvReclamacoes";
            dgvReclamacoes.ReadOnly = true;
            dgvReclamacoes.RowHeadersWidth = 51;
            dgvReclamacoes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReclamacoes.Size = new Size(944, 396);
            dgvReclamacoes.TabIndex = 9;
            dgvReclamacoes.CellClick += DgvReclamacoes_CellClick;
            // 
            // cmbMunicipe
            // 
            cmbMunicipe.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMunicipe.Location = new Point(150, 88);
            cmbMunicipe.Margin = new Padding(4);
            cmbMunicipe.Name = "cmbMunicipe";
            cmbMunicipe.Size = new Size(166, 33);
            cmbMunicipe.TabIndex = 2;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(150, 138);
            txtDescricao.Margin = new Padding(4, 4, 4, 4);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(749, 62);
            txtDescricao.TabIndex = 4;
            // 
            // txtResponsavel
            // 
            txtResponsavel.Location = new Point(150, 212);
            txtResponsavel.Margin = new Padding(4, 4, 4, 4);
            txtResponsavel.Name = "txtResponsavel";
            txtResponsavel.Size = new Size(352, 31);
            txtResponsavel.TabIndex = 6;
            // 
            // btnRegistar
            // 
            btnRegistar.Location = new Point(25, 262);
            btnRegistar.Margin = new Padding(4);
            btnRegistar.Name = "btnRegistar";
            btnRegistar.Size = new Size(150, 38);
            btnRegistar.TabIndex = 7;
            btnRegistar.Text = "Registar";
            btnRegistar.Click += BtnRegistar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(185, 262);
            btnActualizar.Margin = new Padding(4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 38);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(345, 262);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 38);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnResolver
            // 
            btnResolver.Location = new Point(505, 262);
            btnResolver.Margin = new Padding(4);
            btnResolver.Name = "btnResolver";
            btnResolver.Size = new Size(150, 38);
            btnResolver.TabIndex = 10;
            btnResolver.Text = "Resolver";
            btnResolver.Click += BtnResolver_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(113, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reclamações";
            // 
            // lblIdMunicipe
            // 
            lblIdMunicipe.Location = new Point(25, 88);
            lblIdMunicipe.Margin = new Padding(4, 0, 4, 0);
            lblIdMunicipe.Name = "lblIdMunicipe";
            lblIdMunicipe.Size = new Size(125, 31);
            lblIdMunicipe.TabIndex = 1;
            lblIdMunicipe.Text = "ID Município:";
            // 
            // lblDescricao
            // 
            lblDescricao.Location = new Point(25, 138);
            lblDescricao.Margin = new Padding(4, 0, 4, 0);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(125, 31);
            lblDescricao.TabIndex = 3;
            lblDescricao.Text = "Descrição:";
            // 
            // lblResponsavel
            // 
            lblResponsavel.Location = new Point(25, 212);
            lblResponsavel.Margin = new Padding(4, 0, 4, 0);
            lblResponsavel.Name = "lblResponsavel";
            lblResponsavel.Size = new Size(125, 31);
            lblResponsavel.TabIndex = 5;
            lblResponsavel.Text = "Responsável:";
            // 
            // FrmReclamacoes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 750);
            Controls.Add(dgvReclamacoes);
            Controls.Add(btnResolver);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnRegistar);
            Controls.Add(txtResponsavel);
            Controls.Add(lblResponsavel);
            Controls.Add(txtDescricao);
            Controls.Add(lblDescricao);
            Controls.Add(cmbMunicipe);
            Controls.Add(lblIdMunicipe);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmReclamacoes";
            Text = "Gestão de Reclamações";
            ((System.ComponentModel.ISupportInitialize)dgvReclamacoes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
