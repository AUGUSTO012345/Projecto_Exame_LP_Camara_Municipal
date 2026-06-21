namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmRelatorios
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvRelatorio;
        private System.Windows.Forms.ComboBox cmbTipoRelatorio;
        private System.Windows.Forms.Button btnGerar;
        private System.Windows.Forms.Label lblTitle;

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
            dgvRelatorio = new DataGridView();
            cmbTipoRelatorio = new ComboBox();
            btnGerar = new Button();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).BeginInit();
            SuspendLayout();
            // 
            // dgvRelatorio
            // 
            dgvRelatorio.AllowUserToAddRows = false;
            dgvRelatorio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRelatorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorio.Location = new Point(25, 150);
            dgvRelatorio.Margin = new Padding(4, 4, 4, 4);
            dgvRelatorio.Name = "dgvRelatorio";
            dgvRelatorio.ReadOnly = true;
            dgvRelatorio.RowHeadersWidth = 51;
            dgvRelatorio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRelatorio.Size = new Size(947, 572);
            dgvRelatorio.TabIndex = 3;
            // 
            // cmbTipoRelatorio
            // 
            cmbTipoRelatorio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoRelatorio.FormattingEnabled = true;
            cmbTipoRelatorio.Items.AddRange(new object[] { "Todos os Pedidos", "Licenças Emitidas", "Taxas Pendentes", "Todas as Taxas" });
            cmbTipoRelatorio.Location = new Point(25, 69);
            cmbTipoRelatorio.Margin = new Padding(4, 4, 4, 4);
            cmbTipoRelatorio.Name = "cmbTipoRelatorio";
            cmbTipoRelatorio.Size = new Size(374, 33);
            cmbTipoRelatorio.TabIndex = 1;
            // 
            // btnGerar
            // 
            btnGerar.Location = new Point(429, 69);
            btnGerar.Margin = new Padding(4, 4, 4, 4);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(112, 38);
            btnGerar.TabIndex = 2;
            btnGerar.Text = "Gerar";
            btnGerar.Click += BtnGerar_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(184, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Relatórios do Sistema";
            // 
            // FrmRelatorios
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 750);
            Controls.Add(dgvRelatorio);
            Controls.Add(btnGerar);
            Controls.Add(cmbTipoRelatorio);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmRelatorios";
            Text = "Relatórios";
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
