namespace Urna
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.label1 = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.btnConfirma = new System.Windows.Forms.Button();
            this.btnCorrige = new System.Windows.Forms.Button();
            this.btnBranco = new System.Windows.Forms.Button();
            this.lblMensagem = new System.Windows.Forms.Label();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btnResultado = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCandidatos = new System.Windows.Forms.Label();
            this.picFoto = new System.Windows.Forms.PictureBox();
            this.lblNomePreview = new System.Windows.Forms.Label();
            this.lblNumeroPreview = new System.Windows.Forms.Label();
            this.lblPartidoPreview = new System.Windows.Forms.Label();

            this.panelPreview = new System.Windows.Forms.Panel();

            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            this.panelPreview.SuspendLayout();
            this.SuspendLayout();

            // 
            // label1 - Título
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(139, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Urna Eletrônica";

            // 
            // panel1 – Painel dos candidatos e número digitado
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtNumero);
            this.panel1.Controls.Add(this.lblMensagem);
            this.panel1.Controls.Add(this.lblCandidatos);
            this.panel1.Location = new System.Drawing.Point(24, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(350, 220);
            this.panel1.TabIndex = 16;

            // 
            // lblCandidatos — lista superior
            // 
            this.lblCandidatos.AutoSize = false;
            this.lblCandidatos.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblCandidatos.Location = new System.Drawing.Point(10, 10);
            this.lblCandidatos.Size = new System.Drawing.Size(330, 120);
            this.lblCandidatos.Name = "lblCandidatos";
            this.lblCandidatos.Text = "";

            // 
            // txtNumero
            // 
            this.txtNumero.Font = new System.Drawing.Font("Arial", 21.75F);
            this.txtNumero.Location = new System.Drawing.Point(26, 150);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(300, 41);
            this.txtNumero.TabIndex = 1;

            // 
            // lblMensagem
            // 
            this.lblMensagem.AutoSize = true;
            this.lblMensagem.Font = new System.Drawing.Font("Arial", 14.25F);
            this.lblMensagem.Location = new System.Drawing.Point(42, 130);
            this.lblMensagem.Name = "lblMensagem";
            this.lblMensagem.Size = new System.Drawing.Size(0, 22);

            // 
            // painel de preview do candidato
            // 
            this.panelPreview.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPreview.Controls.Add(this.picFoto);
            this.panelPreview.Controls.Add(this.lblNomePreview);
            this.panelPreview.Controls.Add(this.lblNumeroPreview);
            this.panelPreview.Controls.Add(this.lblPartidoPreview);
            this.panelPreview.Location = new System.Drawing.Point(24, 285);
            this.panelPreview.Name = "panelPreview";
            this.panelPreview.Size = new System.Drawing.Size(350, 150);
            this.panelPreview.TabIndex = 30;

            // 
            // picFoto
            // 
            this.picFoto.Location = new System.Drawing.Point(10, 10);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(100, 130);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFoto.TabIndex = 0;
            this.picFoto.TabStop = false;

            // 
            // lblNomePreview
            // 
            this.lblNomePreview.AutoSize = true;
            this.lblNomePreview.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblNomePreview.Location = new System.Drawing.Point(130, 20);
            this.lblNomePreview.Name = "lblNomePreview";
            this.lblNomePreview.Size = new System.Drawing.Size(0, 19);

            // 
            // lblNumeroPreview
            // 
            this.lblNumeroPreview.AutoSize = true;
            this.lblNumeroPreview.Font = new System.Drawing.Font("Arial", 12F);
            this.lblNumeroPreview.Location = new System.Drawing.Point(130, 50);
            this.lblNumeroPreview.Name = "lblNumeroPreview";
            this.lblNumeroPreview.Size = new System.Drawing.Size(0, 18);

            // 
            // lblPartidoPreview
            // 
            this.lblPartidoPreview.AutoSize = true;
            this.lblPartidoPreview.Font = new System.Drawing.Font("Arial", 12F);
            this.lblPartidoPreview.Location = new System.Drawing.Point(130, 80);
            this.lblPartidoPreview.Name = "lblPartidoPreview";
            this.lblPartidoPreview.Size = new System.Drawing.Size(0, 18);

            // -----------------------------
            //  NUMERAÇÃO E BOTÕES ORIGINAIS
            // -----------------------------

            this.btn1.BackColor = System.Drawing.Color.Black;
            this.btn1.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn1.ForeColor = System.Drawing.Color.White;
            this.btn1.Location = new System.Drawing.Point(86, 450);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(50, 50);
            this.btn1.TabIndex = 6;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.Numero_Click);

            this.btn2.BackColor = System.Drawing.Color.Black;
            this.btn2.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn2.ForeColor = System.Drawing.Color.White;
            this.btn2.Location = new System.Drawing.Point(142, 450);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(50, 50);
            this.btn2.TabIndex = 7;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.Numero_Click);

            this.btn3.BackColor = System.Drawing.Color.Black;
            this.btn3.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn3.ForeColor = System.Drawing.Color.White;
            this.btn3.Location = new System.Drawing.Point(198, 450);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(50, 50);
            this.btn3.TabIndex = 8;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.Numero_Click);

            this.btn4.BackColor = System.Drawing.Color.Black;
            this.btn4.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn4.ForeColor = System.Drawing.Color.White;
            this.btn4.Location = new System.Drawing.Point(86, 506);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(50, 50);
            this.btn4.TabIndex = 9;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.Numero_Click);

            this.btn5.BackColor = System.Drawing.Color.Black;
            this.btn5.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn5.ForeColor = System.Drawing.Color.White;
            this.btn5.Location = new System.Drawing.Point(142, 506);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(50, 50);
            this.btn5.TabIndex = 10;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.Numero_Click);

            this.btn6.BackColor = System.Drawing.Color.Black;
            this.btn6.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn6.ForeColor = System.Drawing.Color.White;
            this.btn6.Location = new System.Drawing.Point(198, 506);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(50, 50);
            this.btn6.TabIndex = 11;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.Numero_Click);

            this.btn7.BackColor = System.Drawing.Color.Black;
            this.btn7.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn7.ForeColor = System.Drawing.Color.White;
            this.btn7.Location = new System.Drawing.Point(86, 562);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(50, 50);
            this.btn7.TabIndex = 12;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.Numero_Click);

            this.btn8.BackColor = System.Drawing.Color.Black;
            this.btn8.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn8.ForeColor = System.Drawing.Color.White;
            this.btn8.Location = new System.Drawing.Point(142, 562);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(50, 50);
            this.btn8.TabIndex = 13;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.Numero_Click);

            this.btn9.BackColor = System.Drawing.Color.Black;
            this.btn9.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn9.ForeColor = System.Drawing.Color.White;
            this.btn9.Location = new System.Drawing.Point(198, 562);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(50, 50);
            this.btn9.TabIndex = 14;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.Numero_Click);

            this.btn0.BackColor = System.Drawing.Color.Black;
            this.btn0.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btn0.ForeColor = System.Drawing.Color.White;
            this.btn0.Location = new System.Drawing.Point(142, 618);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(50, 50);
            this.btn0.TabIndex = 15;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = false;
            this.btn0.Click += new System.EventHandler(this.Numero_Click);

            // Branco
            this.btnBranco.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btnBranco.Location = new System.Drawing.Point(280, 450);
            this.btnBranco.Name = "btnBranco";
            this.btnBranco.Size = new System.Drawing.Size(90, 50);
            this.btnBranco.TabIndex = 4;
            this.btnBranco.Text = "Branco";
            this.btnBranco.UseVisualStyleBackColor = true;
            this.btnBranco.Click += new System.EventHandler(this.btnBranco_Click);

            // Corrige
            this.btnCorrige.BackColor = System.Drawing.Color.Red;
            this.btnCorrige.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btnCorrige.Location = new System.Drawing.Point(280, 506);
            this.btnCorrige.Name = "btnCorrige";
            this.btnCorrige.Size = new System.Drawing.Size(90, 50);
            this.btnCorrige.TabIndex = 3;
            this.btnCorrige.Text = "Corrige";
            this.btnCorrige.UseVisualStyleBackColor = false;
            this.btnCorrige.Click += new System.EventHandler(this.btnCorrige_Click);

            // Confirma
            this.btnConfirma.BackColor = System.Drawing.Color.Green;
            this.btnConfirma.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btnConfirma.Location = new System.Drawing.Point(280, 562);
            this.btnConfirma.Name = "btnConfirma";
            this.btnConfirma.Size = new System.Drawing.Size(90, 50);
            this.btnConfirma.TabIndex = 2;
            this.btnConfirma.Text = "Confirma";
            this.btnConfirma.UseVisualStyleBackColor = false;
            this.btnConfirma.Click += new System.EventHandler(this.btnConfirma_Click);

            // Resultado
            this.btnResultado.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnResultado.Font = new System.Drawing.Font("Arial", 14.25F);
            this.btnResultado.Location = new System.Drawing.Point(280, 618);
            this.btnResultado.Name = "btnResultado";
            this.btnResultado.Size = new System.Drawing.Size(90, 50);
            this.btnResultado.TabIndex = 20;
            this.btnResultado.Text = "Resultado";
            this.btnResultado.UseVisualStyleBackColor = false;
            this.btnResultado.Click += new System.EventHandler(this.btnResultado_Click);

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(402, 690);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelPreview);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btn0);
            this.Controls.Add(this.btnBranco);
            this.Controls.Add(this.btnCorrige);
            this.Controls.Add(this.btnConfirma);
            this.Controls.Add(this.btnResultado);

            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Urna Eletrônica";

            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).EndInit();
            this.panelPreview.ResumeLayout(false);
            this.panelPreview.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Button btnConfirma;
        private System.Windows.Forms.Button btnCorrige;
        private System.Windows.Forms.Button btnBranco;
        private System.Windows.Forms.Label lblMensagem;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnResultado;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCandidatos;

        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.PictureBox picFoto;
        private System.Windows.Forms.Label lblNomePreview;
        private System.Windows.Forms.Label lblNumeroPreview;
        private System.Windows.Forms.Label lblPartidoPreview;
    }
}
