namespace CRUD
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNome = new TextBox();
            txtTelefone = new TextBox();
            txtEmail = new TextBox();
            label4 = new Label();
            btnSalvar = new Button();
            Localizar = new TextBox();
            label5 = new Label();
            button1 = new Button();
            lstContatos = new ListView();
            Excluir = new Button();
            btnAtualizar = new Button();
            txtID = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 77);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 123);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "Telefone:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 172);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 2;
            label3.Text = "E-mail:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(72, 69);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(257, 23);
            txtNome.TabIndex = 3;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(72, 164);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(257, 23);
            txtTelefone.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(72, 115);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(257, 23);
            txtEmail.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 39);
            label4.Name = "label4";
            label4.Size = new Size(115, 15);
            label4.TabIndex = 6;
            label4.Text = "Agenda de Contatos";
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(72, 217);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(91, 38);
            btnSalvar.TabIndex = 7;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // Localizar
            // 
            Localizar.Location = new Point(389, 69);
            Localizar.Name = "Localizar";
            Localizar.Size = new Size(255, 23);
            Localizar.TabIndex = 8;            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(389, 39);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 9;
            label5.Text = "Localizar";
            // 
            // button1
            // 
            button1.Location = new Point(665, 51);
            button1.Name = "button1";
            button1.Size = new Size(92, 41);
            button1.TabIndex = 10;
            button1.Text = "Consultar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lstContatos
            // 
            lstContatos.Location = new Point(389, 123);
            lstContatos.Name = "lstContatos";
            lstContatos.Size = new Size(368, 216);
            lstContatos.TabIndex = 11;
            lstContatos.UseCompatibleStateImageBehavior = false;
            // 
            // Excluir
            // 
            Excluir.Location = new Point(109, 355);
            Excluir.Name = "Excluir";
            Excluir.Size = new Size(87, 38);
            Excluir.TabIndex = 12;
            Excluir.Text = "Excluir";
            Excluir.UseVisualStyleBackColor = true;
            Excluir.Click += Excluir_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(16, 355);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(87, 38);
            btnAtualizar.TabIndex = 13;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(16, 326);
            txtID.Name = "txtID";
            txtID.Size = new Size(180, 23);
            txtID.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 308);
            label6.Name = "label6";
            label6.Size = new Size(147, 15);
            label6.TabIndex = 15;
            label6.Text = "ID: (Atualizar Informações)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(txtID);
            Controls.Add(btnAtualizar);
            Controls.Add(Excluir);
            Controls.Add(lstContatos);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(Localizar);
            Controls.Add(btnSalvar);
            Controls.Add(label4);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefone);
            Controls.Add(txtNome);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNome;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private Label label4;
        private Button btnSalvar;
        private TextBox Localizar;
        private Label label5;
        private Button button1;
        private ListView lstContatos;
        private Button Excluir;
        private Button btnAtualizar;
        private TextBox txtID;
        private Label label6;
    }
}
