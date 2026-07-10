namespace SwPix
{
    partial class QRCode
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QRCode));
            PictureQrcode = new PictureBox();
            label2 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            lb_venda = new Label();
            Lb_valor = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PictureQrcode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // PictureQrcode
            // 
            PictureQrcode.Location = new Point(217, 92);
            PictureQrcode.Name = "PictureQrcode";
            PictureQrcode.Size = new Size(329, 304);
            PictureQrcode.SizeMode = PictureBoxSizeMode.CenterImage;
            PictureQrcode.TabIndex = 0;
            PictureQrcode.TabStop = false;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(-7, 399);
            label2.Name = "label2";
            label2.Size = new Size(810, 32);
            label2.TabIndex = 2;
            label2.Text = "Aguardando confirmação de pagamento!";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(597, 345);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(191, 23);
            textBox1.TabIndex = 4;
            textBox1.Text = "TXid";
            textBox1.KeyDown += Form_KeyDown;
            // 
            // button1
            // 
            button1.Location = new Point(674, 316);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "Pagar";
            button1.UseVisualStyleBackColor = true;
            //button1.Click += button1_Click;
            // 
            // lb_venda
            // 
            lb_venda.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lb_venda.AutoEllipsis = true;
            lb_venda.AutoSize = true;
            lb_venda.FlatStyle = FlatStyle.Flat;
            lb_venda.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lb_venda.Location = new Point(270, 9);
            lb_venda.Name = "lb_venda";
            lb_venda.Size = new Size(91, 25);
            lb_venda.TabIndex = 6;
            lb_venda.Text = "lb_venda";
            lb_venda.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Lb_valor
            // 
            Lb_valor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Lb_valor.AutoEllipsis = true;
            Lb_valor.AutoSize = true;
            Lb_valor.FlatStyle = FlatStyle.Flat;
            Lb_valor.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            Lb_valor.Location = new Point(303, 80);
            Lb_valor.Name = "Lb_valor";
            Lb_valor.Size = new Size(90, 28);
            Lb_valor.TabIndex = 7;
            Lb_valor.Text = "Lb_valor";
            Lb_valor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(2, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(174, 55);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // QRCode
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(pictureBox1);
            Controls.Add(Lb_valor);
            Controls.Add(lb_venda);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(PictureQrcode);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "QRCode";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SwPix";
            KeyDown += Form_KeyDown;
            ((System.ComponentModel.ISupportInitialize)PictureQrcode).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox PictureQrcode;
        private Label label2;
        private TextBox textBox1;
        private Button button1;
        private Label lb_venda;
        private Label Lb_valor;
        private PictureBox pictureBox1;
    }
}