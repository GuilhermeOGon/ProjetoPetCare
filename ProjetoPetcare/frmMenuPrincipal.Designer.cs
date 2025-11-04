namespace ProjetoPetcare
{
    partial class frmMenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuPrincipal));
            this.lblPetCare = new System.Windows.Forms.Label();
            this.btnCadCliente = new System.Windows.Forms.Button();
            this.frmCadAnimal = new System.Windows.Forms.Button();
            this.btnCadVeterinario = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblPetCare
            // 
            this.lblPetCare.AutoSize = true;
            this.lblPetCare.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPetCare.Location = new System.Drawing.Point(415, 53);
            this.lblPetCare.Name = "lblPetCare";
            this.lblPetCare.Size = new System.Drawing.Size(97, 25);
            this.lblPetCare.TabIndex = 0;
            this.lblPetCare.Text = "Pet Care";
            // 
            // btnCadCliente
            // 
            this.btnCadCliente.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnCadCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadCliente.Location = new System.Drawing.Point(359, 126);
            this.btnCadCliente.Name = "btnCadCliente";
            this.btnCadCliente.Size = new System.Drawing.Size(205, 60);
            this.btnCadCliente.TabIndex = 1;
            this.btnCadCliente.Text = "Cadastro Cliente";
            this.btnCadCliente.UseVisualStyleBackColor = false;
            this.btnCadCliente.Click += new System.EventHandler(this.btnCadCliente_Click);
            // 
            // frmCadAnimal
            // 
            this.frmCadAnimal.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.frmCadAnimal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frmCadAnimal.Location = new System.Drawing.Point(359, 208);
            this.frmCadAnimal.Name = "frmCadAnimal";
            this.frmCadAnimal.Size = new System.Drawing.Size(205, 60);
            this.frmCadAnimal.TabIndex = 2;
            this.frmCadAnimal.Text = "Cadastro Animal";
            this.frmCadAnimal.UseVisualStyleBackColor = false;
            this.frmCadAnimal.Click += new System.EventHandler(this.frmCadAnimal_Click);
            // 
            // btnCadVeterinario
            // 
            this.btnCadVeterinario.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnCadVeterinario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadVeterinario.Location = new System.Drawing.Point(359, 295);
            this.btnCadVeterinario.Name = "btnCadVeterinario";
            this.btnCadVeterinario.Size = new System.Drawing.Size(205, 60);
            this.btnCadVeterinario.TabIndex = 3;
            this.btnCadVeterinario.Text = "Cadastro Veterinário";
            this.btnCadVeterinario.UseVisualStyleBackColor = false;
            this.btnCadVeterinario.Click += new System.EventHandler(this.btnCadVeterinario_Click);
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.Location = new System.Drawing.Point(359, 440);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(205, 60);
            this.btnSair.TabIndex = 4;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // frmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnCadVeterinario);
            this.Controls.Add(this.frmCadAnimal);
            this.Controls.Add(this.btnCadCliente);
            this.Controls.Add(this.lblPetCare);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu Principal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPetCare;
        private System.Windows.Forms.Button btnCadCliente;
        private System.Windows.Forms.Button frmCadAnimal;
        private System.Windows.Forms.Button btnCadVeterinario;
        private System.Windows.Forms.Button btnSair;
    }
}