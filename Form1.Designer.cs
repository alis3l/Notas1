namespace Notas1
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
            btnCarcular = new Button();
            txtNota1 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            txtResultado = new Label();
            txtNota3 = new Label();
            txtNota4 = new Label();
            txtNota2 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox6 = new TextBox();
            SuspendLayout();
            // 
            // btnCarcular
            // 
            btnCarcular.Location = new Point(204, 410);
            btnCarcular.Name = "btnCarcular";
            btnCarcular.Size = new Size(159, 34);
            btnCarcular.TabIndex = 0;
            btnCarcular.Text = "Calcular";
            btnCarcular.UseVisualStyleBackColor = true;
            // 
            // txtNota1
            // 
            txtNota1.AutoSize = true;
            txtNota1.Location = new Point(87, 66);
            txtNota1.Name = "txtNota1";
            txtNota1.Size = new Size(61, 25);
            txtNota1.TabIndex = 1;
            txtNota1.Text = "Nota1";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(40, 105);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(244, 365);
            label1.Name = "label1";
            label1.Size = new Size(90, 25);
            label1.TabIndex = 3;
            label1.Text = "Promedio";
            // 
            // txtResultado
            // 
            txtResultado.AutoSize = true;
            txtResultado.Location = new Point(398, 499);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(90, 25);
            txtResultado.TabIndex = 4;
            txtResultado.Text = "Resultado";
            // 
            // txtNota3
            // 
            txtNota3.AutoSize = true;
            txtNota3.Location = new Point(87, 216);
            txtNota3.Name = "txtNota3";
            txtNota3.Size = new Size(66, 25);
            txtNota3.TabIndex = 6;
            txtNota3.Text = "Nota 3";
            // 
            // txtNota4
            // 
            txtNota4.AutoSize = true;
            txtNota4.Location = new Point(413, 216);
            txtNota4.Name = "txtNota4";
            txtNota4.Size = new Size(66, 25);
            txtNota4.TabIndex = 7;
            txtNota4.Text = "Nota 4";
            // 
            // txtNota2
            // 
            txtNota2.AutoSize = true;
            txtNota2.Location = new Point(413, 66);
            txtNota2.Name = "txtNota2";
            txtNota2.Size = new Size(66, 25);
            txtNota2.TabIndex = 8;
            txtNota2.Text = "Nota 2";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(367, 105);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 31);
            textBox2.TabIndex = 9;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(40, 266);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 31);
            textBox3.TabIndex = 10;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(367, 266);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(150, 31);
            textBox4.TabIndex = 11;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(367, 545);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(150, 31);
            textBox6.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(592, 638);
            Controls.Add(textBox6);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(txtNota2);
            Controls.Add(txtNota4);
            Controls.Add(txtNota3);
            Controls.Add(txtResultado);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(txtNota1);
            Controls.Add(btnCarcular);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCarcular;
        private Label txtNota1;
        private TextBox textBox1;
        private Label label1;
        private Label txtResultado;
        private Label txtNota3;
        private Label txtNota4;
        private Label txtNota2;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox6;
    }
}
