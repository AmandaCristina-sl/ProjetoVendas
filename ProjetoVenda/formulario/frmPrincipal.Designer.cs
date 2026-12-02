namespace ProjetoVenda.formulario
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            lblUsername = new Label();
            btnCadFuncionario = new Button();
            btnCadastrarProduto = new Button();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            btnRelatorioMensal = new Button();
            btnCadastroVenda = new Button();
            btnPerfilUsuario = new Button();
            btnSair = new Button();
            panel1 = new Panel();
            lblTitulo = new Label();
            painelPrincipal = new Panel();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.BackColor = Color.GhostWhite;
            lblUsername.Font = new Font("Microsoft JhengHei UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(150, 39);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(192, 25);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Nome do usuário";
            lblUsername.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnCadFuncionario
            // 
            btnCadFuncionario.BackColor = Color.DarkSlateBlue;
            btnCadFuncionario.FlatAppearance.BorderColor = Color.FromArgb(128, 128, 255);
            btnCadFuncionario.FlatAppearance.BorderSize = 3;
            btnCadFuncionario.FlatStyle = FlatStyle.Flat;
            btnCadFuncionario.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadFuncionario.ForeColor = Color.Lavender;
            btnCadFuncionario.Image = Properties.Resources.funcionariosCad;
            btnCadFuncionario.ImageAlign = ContentAlignment.MiddleLeft;
            btnCadFuncionario.Location = new Point(93, 396);
            btnCadFuncionario.Margin = new Padding(3, 4, 3, 4);
            btnCadFuncionario.Name = "btnCadFuncionario";
            btnCadFuncionario.Size = new Size(270, 68);
            btnCadFuncionario.TabIndex = 2;
            btnCadFuncionario.Text = "Cadastrar Funcionário";
            btnCadFuncionario.TextAlign = ContentAlignment.MiddleRight;
            btnCadFuncionario.UseVisualStyleBackColor = false;
            btnCadFuncionario.Click += btnCadFuncionario_Click;
            // 
            // btnCadastrarProduto
            // 
            btnCadastrarProduto.BackColor = Color.DarkSlateBlue;
            btnCadastrarProduto.BackgroundImageLayout = ImageLayout.Zoom;
            btnCadastrarProduto.FlatAppearance.BorderColor = Color.MediumSlateBlue;
            btnCadastrarProduto.FlatAppearance.BorderSize = 3;
            btnCadastrarProduto.FlatStyle = FlatStyle.Flat;
            btnCadastrarProduto.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadastrarProduto.ForeColor = Color.Lavender;
            btnCadastrarProduto.Image = Properties.Resources.Produtos__2_;
            btnCadastrarProduto.ImageAlign = ContentAlignment.MiddleLeft;
            btnCadastrarProduto.Location = new Point(93, 294);
            btnCadastrarProduto.Margin = new Padding(3, 4, 3, 4);
            btnCadastrarProduto.Name = "btnCadastrarProduto";
            btnCadastrarProduto.Size = new Size(270, 66);
            btnCadastrarProduto.TabIndex = 1;
            btnCadastrarProduto.Text = "Cadastrar Produto";
            btnCadastrarProduto.TextAlign = ContentAlignment.MiddleRight;
            btnCadastrarProduto.UseVisualStyleBackColor = false;
            btnCadastrarProduto.Click += btnCadastrarProduto_Click;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(btnRelatorioMensal);
            panel2.Controls.Add(btnCadastroVenda);
            panel2.Controls.Add(btnPerfilUsuario);
            panel2.Controls.Add(btnSair);
            panel2.Controls.Add(btnCadastrarProduto);
            panel2.Controls.Add(btnCadFuncionario);
            panel2.Controls.Add(lblUsername);
            panel2.Dock = DockStyle.Right;
            panel2.ForeColor = SystemColors.ActiveCaptionText;
            panel2.Location = new Point(920, 0);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(433, 1175);
            panel2.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.funcionario__2_;
            pictureBox1.Location = new Point(66, 39);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(77, 79);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // btnRelatorioMensal
            // 
            btnRelatorioMensal.BackColor = Color.DarkSlateBlue;
            btnRelatorioMensal.FlatAppearance.BorderColor = Color.FromArgb(128, 128, 255);
            btnRelatorioMensal.FlatAppearance.BorderSize = 3;
            btnRelatorioMensal.FlatStyle = FlatStyle.Flat;
            btnRelatorioMensal.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRelatorioMensal.ForeColor = Color.Lavender;
            btnRelatorioMensal.Image = (Image)resources.GetObject("btnRelatorioMensal.Image");
            btnRelatorioMensal.ImageAlign = ContentAlignment.MiddleLeft;
            btnRelatorioMensal.Location = new Point(93, 606);
            btnRelatorioMensal.Margin = new Padding(3, 4, 3, 4);
            btnRelatorioMensal.Name = "btnRelatorioMensal";
            btnRelatorioMensal.Size = new Size(270, 68);
            btnRelatorioMensal.TabIndex = 3;
            btnRelatorioMensal.Text = "Relatório Mensal";
            btnRelatorioMensal.TextAlign = ContentAlignment.MiddleRight;
            btnRelatorioMensal.UseVisualStyleBackColor = false;
            btnRelatorioMensal.Click += btnRelatorioMensal_Click;
            // 
            // btnCadastroVenda
            // 
            btnCadastroVenda.BackColor = Color.DarkSlateBlue;
            btnCadastroVenda.FlatAppearance.BorderColor = Color.FromArgb(128, 128, 255);
            btnCadastroVenda.FlatAppearance.BorderSize = 3;
            btnCadastroVenda.FlatStyle = FlatStyle.Flat;
            btnCadastroVenda.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadastroVenda.ForeColor = Color.Lavender;
            btnCadastroVenda.Image = Properties.Resources.vendas;
            btnCadastroVenda.ImageAlign = ContentAlignment.MiddleLeft;
            btnCadastroVenda.Location = new Point(93, 504);
            btnCadastroVenda.Margin = new Padding(3, 4, 3, 4);
            btnCadastroVenda.Name = "btnCadastroVenda";
            btnCadastroVenda.Size = new Size(270, 68);
            btnCadastroVenda.TabIndex = 3;
            btnCadastroVenda.Text = "Cadastrar Venda";
            btnCadastroVenda.TextAlign = ContentAlignment.MiddleRight;
            btnCadastroVenda.UseVisualStyleBackColor = false;
            btnCadastroVenda.Click += btnCadastroVenda_Click;
            // 
            // btnPerfilUsuario
            // 
            btnPerfilUsuario.Location = new Point(150, 68);
            btnPerfilUsuario.Margin = new Padding(3, 4, 3, 4);
            btnPerfilUsuario.Name = "btnPerfilUsuario";
            btnPerfilUsuario.Size = new Size(192, 49);
            btnPerfilUsuario.TabIndex = 4;
            btnPerfilUsuario.Text = "Perfil do Usuário";
            btnPerfilUsuario.UseVisualStyleBackColor = true;
            btnPerfilUsuario.Click += btnPerfilUsuario_Click;
            // 
            // btnSair
            // 
            btnSair.Image = Properties.Resources.sair;
            btnSair.ImageAlign = ContentAlignment.MiddleLeft;
            btnSair.Location = new Point(150, 1056);
            btnSair.Margin = new Padding(3, 4, 3, 4);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(166, 49);
            btnSair.TabIndex = 5;
            btnSair.Text = "Sair do Sistema";
            btnSair.TextAlign = ContentAlignment.MiddleRight;
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(920, 149);
            panel1.TabIndex = 4;
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.DarkSlateBlue;
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Microsoft JhengHei UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.Lavender;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(920, 149);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Título da tela";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // painelPrincipal
            // 
            painelPrincipal.Dock = DockStyle.Fill;
            painelPrincipal.Location = new Point(0, 149);
            painelPrincipal.Margin = new Padding(3, 4, 3, 4);
            painelPrincipal.Name = "painelPrincipal";
            painelPrincipal.Size = new Size(920, 1026);
            painelPrincipal.TabIndex = 5;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(1353, 1175);
            Controls.Add(painelPrincipal);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1369, 1138);
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tela Inicial";
            Load += frmPrincipal_Load;
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblUsername;
        private Button btnCadFuncionario;
        private Button btnCadastrarProduto;
        private Panel panel2;
        private Panel panel1;
        private Panel painelPrincipal;
        private Button btnSair;
        private Button btnPerfilUsuario;
        private Button btnCadastroVenda;
        private Label lblTitulo;
        private PictureBox pictureBox1;
        private Button btnRelatorioMensal;
    }
}