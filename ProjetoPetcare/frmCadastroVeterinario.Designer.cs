namespace ProjetoPetcare
{
    partial class frmCadastroVeterinario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadastroVeterinario));
            this.btnVoltar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.gpbDadosDoCliente = new System.Windows.Forms.GroupBox();
            this.cbbprofissao = new System.Windows.Forms.ComboBox();
            this.txtRM = new System.Windows.Forms.TextBox();
            this.lblRM = new System.Windows.Forms.Label();
            this.lblProfissao = new System.Windows.Forms.Label();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.lblnome = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gpbDadosDoCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnVoltar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoltar.Location = new System.Drawing.Point(602, 455);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(160, 40);
            this.btnVoltar.TabIndex = 6;
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpar.Location = new System.Drawing.Point(374, 455);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(160, 40);
            this.btnLimpar.TabIndex = 5;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnNovo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNovo.Location = new System.Drawing.Point(133, 455);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(160, 40);
            this.btnNovo.TabIndex = 4;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // gpbDadosDoCliente
            // 
            this.gpbDadosDoCliente.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.gpbDadosDoCliente.Controls.Add(this.cbbprofissao);
            this.gpbDadosDoCliente.Controls.Add(this.txtRM);
            this.gpbDadosDoCliente.Controls.Add(this.lblRM);
            this.gpbDadosDoCliente.Controls.Add(this.lblProfissao);
            this.gpbDadosDoCliente.Controls.Add(this.txtnome);
            this.gpbDadosDoCliente.Controls.Add(this.lblnome);
            this.gpbDadosDoCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbDadosDoCliente.Location = new System.Drawing.Point(32, 35);
            this.gpbDadosDoCliente.Name = "gpbDadosDoCliente";
            this.gpbDadosDoCliente.Size = new System.Drawing.Size(589, 254);
            this.gpbDadosDoCliente.TabIndex = 7;
            this.gpbDadosDoCliente.TabStop = false;
            this.gpbDadosDoCliente.Text = "Dados do Cliente";
            // 
            // cbbprofissao
            // 
            this.cbbprofissao.FormattingEnabled = true;
            this.cbbprofissao.Items.AddRange(new object[] {
            "Auxiliar/Técnico em Veterinária",
            "Enfermeiro(a) Veterinário(a)",
            "Veterinário(a) Residente ou Estagiário(a)",
            "Médico(a) Veterinário(a)"});
            this.cbbprofissao.Location = new System.Drawing.Point(135, 120);
            this.cbbprofissao.Name = "cbbprofissao";
            this.cbbprofissao.Size = new System.Drawing.Size(167, 30);
            this.cbbprofissao.TabIndex = 2;
            // 
            // txtRM
            // 
            this.txtRM.Location = new System.Drawing.Point(134, 188);
            this.txtRM.Name = "txtRM";
            this.txtRM.Size = new System.Drawing.Size(129, 28);
            this.txtRM.TabIndex = 3;
            // 
            // lblRM
            // 
            this.lblRM.AutoSize = true;
            this.lblRM.Location = new System.Drawing.Point(43, 188);
            this.lblRM.Name = "lblRM";
            this.lblRM.Size = new System.Drawing.Size(37, 22);
            this.lblRM.TabIndex = 4;
            this.lblRM.Text = "RM";
            // 
            // lblProfissao
            // 
            this.lblProfissao.AutoSize = true;
            this.lblProfissao.Location = new System.Drawing.Point(43, 123);
            this.lblProfissao.Name = "lblProfissao";
            this.lblProfissao.Size = new System.Drawing.Size(85, 22);
            this.lblProfissao.TabIndex = 2;
            this.lblProfissao.Text = "Profissão";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(134, 66);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(194, 28);
            this.txtnome.TabIndex = 1;
            // 
            // lblnome
            // 
            this.lblnome.AutoSize = true;
            this.lblnome.Location = new System.Drawing.Point(43, 66);
            this.lblnome.Name = "lblnome";
            this.lblnome.Size = new System.Drawing.Size(57, 22);
            this.lblnome.TabIndex = 0;
            this.lblnome.Text = "Nome";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(627, 35);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(261, 254);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // frmCadastroVeterinario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.gpbDadosDoCliente);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnNovo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCadastroVeterinario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro Veterinario";
            this.gpbDadosDoCliente.ResumeLayout(false);
            this.gpbDadosDoCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.GroupBox gpbDadosDoCliente;
        private System.Windows.Forms.TextBox txtRM;
        private System.Windows.Forms.Label lblRM;
        private System.Windows.Forms.Label lblProfissao;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.Label lblnome;
        private System.Windows.Forms.ComboBox cbbprofissao;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}