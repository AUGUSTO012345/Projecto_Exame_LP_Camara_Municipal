namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmServicos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvServicos;
        private System.Windows.Forms.ComboBox cmbMunicipe;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.DateTimePicker dtpAgendamento;
        private System.Windows.Forms.Button btnAgendar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnConcluir;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIdMunicipe;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Label lblAgendamento;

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
            dgvServicos = new DataGridView();
            cmbMunicipe = new ComboBox();
            txtNome = new TextBox();
            txtDescricao = new TextBox();
            dtpAgendamento = new DateTimePicker();
            btnAgendar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnConcluir = new Button();
            lblTitle = new Label();
            lblIdMunicipe = new Label();
            lblNome = new Label();
            lblDescricao = new Label();
            lblAgendamento = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvServicos).BeginInit();
            SuspendLayout();
            // 
            // dgvServicos
            // 
            dgvServicos.AllowUserToAddRows = false;
            dgvServicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicos.Location = new Point(25, 351);
            dgvServicos.Margin = new Padding(4, 4, 4, 4);
            dgvServicos.Name = "dgvServicos";
            dgvServicos.ReadOnly = true;
            dgvServicos.RowHeadersWidth = 51;
            dgvServicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicos.Size = new Size(945, 375);
            dgvServicos.TabIndex = 11;
            dgvServicos.CellClick += DgvServicos_CellClick;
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
            // txtNome
            // 
            txtNome.Location = new Point(375, 88);
            txtNome.Margin = new Padding(4, 4, 4, 4);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(524, 31);
            txtNome.TabIndex = 4;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(150, 138);
            txtDescricao.Margin = new Padding(4, 4, 4, 4);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(749, 62);
            txtDescricao.TabIndex = 6;
            // 
            // dtpAgendamento
            // 
            dtpAgendamento.Format = DateTimePickerFormat.Short;
            dtpAgendamento.Location = new Point(252, 223);
            dtpAgendamento.Margin = new Padding(4, 4, 4, 4);
            dtpAgendamento.Name = "dtpAgendamento";
            dtpAgendamento.Size = new Size(186, 31);
            dtpAgendamento.TabIndex = 8;
            dtpAgendamento.ValueChanged += dtpAgendamento_ValueChanged;
            // 
            // btnAgendar
            // 
            btnAgendar.Location = new Point(25, 274);
            btnAgendar.Margin = new Padding(4);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(150, 50);
            btnAgendar.TabIndex = 9;
            btnAgendar.Text = "Agendar";
            btnAgendar.Click += BtnAgendar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(185, 274);
            btnActualizar.Margin = new Padding(4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 50);
            btnActualizar.TabIndex = 10;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(345, 274);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 50);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnConcluir
            // 
            btnConcluir.Location = new Point(505, 274);
            btnConcluir.Margin = new Padding(4);
            btnConcluir.Name = "btnConcluir";
            btnConcluir.Size = new Size(150, 50);
            btnConcluir.TabIndex = 12;
            btnConcluir.Text = "Concluir";
            btnConcluir.Click += BtnConcluir_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(149, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Serviços Urbanos";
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
            // lblNome
            // 
            lblNome.Location = new Point(312, 88);
            lblNome.Margin = new Padding(4, 0, 4, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(62, 31);
            lblNome.TabIndex = 3;
            lblNome.Text = "Nome:";
            // 
            // lblDescricao
            // 
            lblDescricao.Location = new Point(25, 138);
            lblDescricao.Margin = new Padding(4, 0, 4, 0);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(125, 31);
            lblDescricao.TabIndex = 5;
            lblDescricao.Text = "Descrição:";
            // 
            // lblAgendamento
            // 
            lblAgendamento.Location = new Point(25, 223);
            lblAgendamento.Margin = new Padding(4, 0, 4, 0);
            lblAgendamento.Name = "lblAgendamento";
            lblAgendamento.Size = new Size(209, 31);
            lblAgendamento.TabIndex = 7;
            lblAgendamento.Text = "Data de Agendamento:";
            // 
            // FrmServicos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 750);
            Controls.Add(dgvServicos);
            Controls.Add(btnConcluir);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgendar);
            Controls.Add(dtpAgendamento);
            Controls.Add(lblAgendamento);
            Controls.Add(txtDescricao);
            Controls.Add(lblDescricao);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(cmbMunicipe);
            Controls.Add(lblIdMunicipe);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmServicos";
            Text = "Gestão de Serviços";
            ((System.ComponentModel.ISupportInitialize)dgvServicos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
