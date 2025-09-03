namespace Projeto_Nardo
{
    partial class Form7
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form7));
            this.label10 = new System.Windows.Forms.Label();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.Txt_Senha = new System.Windows.Forms.TextBox();
            this.Mask_Tel = new System.Windows.Forms.MaskedTextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.Mask_CPF = new System.Windows.Forms.MaskedTextBox();
            this.Txt_Nome = new System.Windows.Forms.TextBox();
            this.CBX_DEFICIENCIA = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.CBX_ACOMPANHANTE = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.Txt_Nascimento = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.Txt_Email = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.Pic_Image = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.Btn_Voltar = new Guna.UI2.WinForms.Guna2Button();
            this.Btn_Salvar = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).BeginInit();
            this.SuspendLayout();
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.White;
            this.label10.Dock = System.Windows.Forms.DockStyle.Top;
            this.label10.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(3)))), ((int)(((byte)(168)))));
            this.label10.Location = new System.Drawing.Point(0, 0);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(1124, 37);
            this.label10.TabIndex = 78;
            this.label10.Text = "Meu Perfil";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // guna2Button2
            // 
            this.guna2Button2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button2.BorderColor = System.Drawing.Color.Goldenrod;
            this.guna2Button2.BorderRadius = 5;
            this.guna2Button2.BorderThickness = 2;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.White;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button2.ForeColor = System.Drawing.Color.Black;
            this.guna2Button2.Location = new System.Drawing.Point(728, 776);
            this.guna2Button2.Margin = new System.Windows.Forms.Padding(4);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(89, 30);
            this.guna2Button2.TabIndex = 75;
            this.guna2Button2.Text = "Editar";
            // 
            // Txt_Senha
            // 
            this.Txt_Senha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Txt_Senha.Enabled = false;
            this.Txt_Senha.Location = new System.Drawing.Point(316, 534);
            this.Txt_Senha.Margin = new System.Windows.Forms.Padding(4);
            this.Txt_Senha.Name = "Txt_Senha";
            this.Txt_Senha.Size = new System.Drawing.Size(473, 22);
            this.Txt_Senha.TabIndex = 70;
            // 
            // Mask_Tel
            // 
            this.Mask_Tel.Enabled = false;
            this.Mask_Tel.Location = new System.Drawing.Point(316, 391);
            this.Mask_Tel.Margin = new System.Windows.Forms.Padding(4);
            this.Mask_Tel.Mask = "(99)99999-999";
            this.Mask_Tel.Name = "Mask_Tel";
            this.Mask_Tel.Size = new System.Drawing.Size(473, 22);
            this.Mask_Tel.TabIndex = 74;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Location = new System.Drawing.Point(315, 301);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(36, 16);
            this.label17.TabIndex = 66;
            this.label17.Text = "CPF:";
            // 
            // Mask_CPF
            // 
            this.Mask_CPF.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.Mask_CPF.Enabled = false;
            this.Mask_CPF.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Mask_CPF.Location = new System.Drawing.Point(315, 318);
            this.Mask_CPF.Margin = new System.Windows.Forms.Padding(12, 11, 12, 11);
            this.Mask_CPF.Mask = "000.000.000-00";
            this.Mask_CPF.Name = "Mask_CPF";
            this.Mask_CPF.Size = new System.Drawing.Size(473, 22);
            this.Mask_CPF.TabIndex = 73;
            // 
            // Txt_Nome
            // 
            this.Txt_Nome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Txt_Nome.Enabled = false;
            this.Txt_Nome.Location = new System.Drawing.Point(316, 187);
            this.Txt_Nome.Margin = new System.Windows.Forms.Padding(4);
            this.Txt_Nome.Name = "Txt_Nome";
            this.Txt_Nome.Size = new System.Drawing.Size(473, 22);
            this.Txt_Nome.TabIndex = 67;
            // 
            // CBX_DEFICIENCIA
            // 
            this.CBX_DEFICIENCIA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CBX_DEFICIENCIA.Enabled = false;
            this.CBX_DEFICIENCIA.FormattingEnabled = true;
            this.CBX_DEFICIENCIA.Location = new System.Drawing.Point(316, 641);
            this.CBX_DEFICIENCIA.Margin = new System.Windows.Forms.Padding(4);
            this.CBX_DEFICIENCIA.Name = "CBX_DEFICIENCIA";
            this.CBX_DEFICIENCIA.Size = new System.Drawing.Size(473, 24);
            this.CBX_DEFICIENCIA.TabIndex = 72;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Enabled = false;
            this.label16.Location = new System.Drawing.Point(312, 514);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(46, 16);
            this.label16.TabIndex = 65;
            this.label16.Text = "Senha";
            // 
            // CBX_ACOMPANHANTE
            // 
            this.CBX_ACOMPANHANTE.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CBX_ACOMPANHANTE.Enabled = false;
            this.CBX_ACOMPANHANTE.FormattingEnabled = true;
            this.CBX_ACOMPANHANTE.Location = new System.Drawing.Point(316, 709);
            this.CBX_ACOMPANHANTE.Margin = new System.Windows.Forms.Padding(4);
            this.CBX_ACOMPANHANTE.Name = "CBX_ACOMPANHANTE";
            this.CBX_ACOMPANHANTE.Size = new System.Drawing.Size(473, 24);
            this.CBX_ACOMPANHANTE.TabIndex = 71;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Enabled = false;
            this.label15.Location = new System.Drawing.Point(312, 621);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(139, 16);
            this.label15.TabIndex = 64;
            this.label15.Text = "Tipo(s) de Deficiência";
            // 
            // Txt_Nascimento
            // 
            this.Txt_Nascimento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Txt_Nascimento.Enabled = false;
            this.Txt_Nascimento.Location = new System.Drawing.Point(316, 257);
            this.Txt_Nascimento.Margin = new System.Windows.Forms.Padding(4);
            this.Txt_Nascimento.Name = "Txt_Nascimento";
            this.Txt_Nascimento.Size = new System.Drawing.Size(473, 22);
            this.Txt_Nascimento.TabIndex = 68;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Enabled = false;
            this.label14.Location = new System.Drawing.Point(312, 690);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(105, 16);
            this.label14.TabIndex = 63;
            this.label14.Text = "Acompanhante?";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Enabled = false;
            this.label8.Location = new System.Drawing.Point(312, 169);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 16);
            this.label8.TabIndex = 59;
            this.label8.Text = "Nome Completo";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Enabled = false;
            this.label9.Location = new System.Drawing.Point(312, 237);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 16);
            this.label9.TabIndex = 62;
            this.label9.Text = "Nascimento";
            // 
            // Txt_Email
            // 
            this.Txt_Email.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Txt_Email.Enabled = false;
            this.Txt_Email.Location = new System.Drawing.Point(316, 466);
            this.Txt_Email.Margin = new System.Windows.Forms.Padding(4);
            this.Txt_Email.Name = "Txt_Email";
            this.Txt_Email.Size = new System.Drawing.Size(473, 22);
            this.Txt_Email.TabIndex = 69;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Enabled = false;
            this.label11.Location = new System.Drawing.Point(312, 448);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 16);
            this.label11.TabIndex = 60;
            this.label11.Text = "Email";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Enabled = false;
            this.label13.Location = new System.Drawing.Point(312, 371);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(61, 16);
            this.label13.TabIndex = 61;
            this.label13.Text = "Telefone";
            // 
            // Pic_Image
            // 
            this.Pic_Image.BackColor = System.Drawing.Color.Transparent;
            this.Pic_Image.Image = ((System.Drawing.Image)(resources.GetObject("Pic_Image.Image")));
            this.Pic_Image.ImageRotate = 0F;
            this.Pic_Image.Location = new System.Drawing.Point(883, 137);
            this.Pic_Image.Margin = new System.Windows.Forms.Padding(4);
            this.Pic_Image.Name = "Pic_Image";
            this.Pic_Image.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.Pic_Image.Size = new System.Drawing.Size(160, 138);
            this.Pic_Image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_Image.TabIndex = 58;
            this.Pic_Image.TabStop = false;
            this.Pic_Image.Click += new System.EventHandler(this.Pic_Image_Click);
            // 
            // Btn_Voltar
            // 
            this.Btn_Voltar.BackColor = System.Drawing.Color.Transparent;
            this.Btn_Voltar.BorderColor = System.Drawing.Color.Goldenrod;
            this.Btn_Voltar.BorderRadius = 5;
            this.Btn_Voltar.BorderThickness = 2;
            this.Btn_Voltar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Btn_Voltar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Btn_Voltar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Btn_Voltar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Btn_Voltar.FillColor = System.Drawing.Color.White;
            this.Btn_Voltar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Voltar.ForeColor = System.Drawing.Color.Black;
            this.Btn_Voltar.Location = new System.Drawing.Point(105, 841);
            this.Btn_Voltar.Margin = new System.Windows.Forms.Padding(4);
            this.Btn_Voltar.Name = "Btn_Voltar";
            this.Btn_Voltar.Size = new System.Drawing.Size(100, 30);
            this.Btn_Voltar.TabIndex = 79;
            this.Btn_Voltar.Text = "Voltar";
            this.Btn_Voltar.Click += new System.EventHandler(this.Btn_Voltar_Click);
            // 
            // Btn_Salvar
            // 
            this.Btn_Salvar.BackColor = System.Drawing.Color.Transparent;
            this.Btn_Salvar.BorderColor = System.Drawing.Color.Goldenrod;
            this.Btn_Salvar.BorderRadius = 5;
            this.Btn_Salvar.BorderThickness = 2;
            this.Btn_Salvar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Btn_Salvar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Btn_Salvar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Btn_Salvar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Btn_Salvar.FillColor = System.Drawing.Color.White;
            this.Btn_Salvar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Salvar.ForeColor = System.Drawing.Color.Black;
            this.Btn_Salvar.Location = new System.Drawing.Point(883, 841);
            this.Btn_Salvar.Margin = new System.Windows.Forms.Padding(4);
            this.Btn_Salvar.Name = "Btn_Salvar";
            this.Btn_Salvar.Size = new System.Drawing.Size(100, 30);
            this.Btn_Salvar.TabIndex = 80;
            this.Btn_Salvar.Text = "Salvar";
            this.Btn_Salvar.Click += new System.EventHandler(this.Btn_Salvar_Click);
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1124, 928);
            this.Controls.Add(this.Btn_Salvar);
            this.Controls.Add(this.Btn_Voltar);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.guna2Button2);
            this.Controls.Add(this.Txt_Senha);
            this.Controls.Add(this.Mask_Tel);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.Mask_CPF);
            this.Controls.Add(this.Txt_Nome);
            this.Controls.Add(this.CBX_DEFICIENCIA);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.CBX_ACOMPANHANTE);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.Txt_Nascimento);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.Txt_Email);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.Pic_Image);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form7";
            this.Text = "Form7";
            this.Load += new System.EventHandler(this.Form7_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label label10;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        public System.Windows.Forms.TextBox Txt_Senha;
        private System.Windows.Forms.MaskedTextBox Mask_Tel;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.MaskedTextBox Mask_CPF;
        private System.Windows.Forms.TextBox Txt_Nome;
        private System.Windows.Forms.ComboBox CBX_DEFICIENCIA;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox CBX_ACOMPANHANTE;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox Txt_Nascimento;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        public System.Windows.Forms.TextBox Txt_Email;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label13;
        private Guna.UI2.WinForms.Guna2CirclePictureBox Pic_Image;
        private Guna.UI2.WinForms.Guna2Button Btn_Voltar;
        private Guna.UI2.WinForms.Guna2Button Btn_Salvar;
    }
}