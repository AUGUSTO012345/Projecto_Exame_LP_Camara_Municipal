namespace SGCamaraMunicipalGrupo27.Forms
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem menuMunicipe;
        private System.Windows.Forms.ToolStripMenuItem menuPedido;
        private System.Windows.Forms.ToolStripMenuItem menuLicenca;
        private System.Windows.Forms.ToolStripMenuItem menuTaxa;
        private System.Windows.Forms.ToolStripMenuItem menuReclamacao;
        private System.Windows.Forms.ToolStripMenuItem menuServico;
        private System.Windows.Forms.ToolStripMenuItem menuRelatorio;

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
            menuPrincipal = new MenuStrip();
            menuMunicipe = new ToolStripMenuItem();
            menuPedido = new ToolStripMenuItem();
            menuLicenca = new ToolStripMenuItem();
            menuTaxa = new ToolStripMenuItem();
            menuReclamacao = new ToolStripMenuItem();
            menuServico = new ToolStripMenuItem();
            menuRelatorio = new ToolStripMenuItem();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.ImageScalingSize = new Size(24, 24);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { menuMunicipe, menuPedido, menuLicenca, menuTaxa, menuReclamacao, menuServico, menuRelatorio });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Padding = new Padding(12);
            menuPrincipal.Size = new Size(1250, 53);
            menuPrincipal.TabIndex = 0;
            menuPrincipal.Text = "menuStrip1";
            // 
            // menuMunicipe
            // 
            menuMunicipe.Name = "menuMunicipe";
            menuMunicipe.Size = new Size(108, 29);
            menuMunicipe.Text = "Municípes";
            menuMunicipe.Click += MenuMunicipe_Click;
            // 
            // menuPedido
            // 
            menuPedido.Name = "menuPedido";
            menuPedido.Size = new Size(91, 29);
            menuPedido.Text = "Pedidos";
            menuPedido.Click += MenuPedido_Click;
            // 
            // menuLicenca
            // 
            menuLicenca.Name = "menuLicenca";
            menuLicenca.Size = new Size(92, 29);
            menuLicenca.Text = "Licenças";
            menuLicenca.Click += MenuLicenca_Click;
            // 
            // menuTaxa
            // 
            menuTaxa.Name = "menuTaxa";
            menuTaxa.Size = new Size(69, 29);
            menuTaxa.Text = "Taxas";
            menuTaxa.Click += MenuTaxa_Click;
            // 
            // menuReclamacao
            // 
            menuReclamacao.Name = "menuReclamacao";
            menuReclamacao.Size = new Size(129, 29);
            menuReclamacao.Text = "Reclamações";
            menuReclamacao.Click += MenuReclamacao_Click;
            // 
            // menuServico
            // 
            menuServico.Name = "menuServico";
            menuServico.Size = new Size(93, 29);
            menuServico.Text = "Serviços";
            menuServico.Click += MenuServico_Click;
            // 
            // menuRelatorio
            // 
            menuRelatorio.Name = "menuRelatorio";
            menuRelatorio.Size = new Size(106, 29);
            menuRelatorio.Text = "Relatórios";
            menuRelatorio.Click += MenuRelatorio_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 875);
            Controls.Add(menuPrincipal);
            IsMdiContainer = true;
            MainMenuStrip = menuPrincipal;
            Margin = new Padding(4);
            Name = "FrmPrincipal";
            Text = "Sistema de Gestão de Câmara Municipal";
            WindowState = FormWindowState.Maximized;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
