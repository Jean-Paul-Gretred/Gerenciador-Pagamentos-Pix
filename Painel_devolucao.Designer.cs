namespace SwPix
{
    partial class Painel_devolucao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Painel_devolucao));
            panel1 = new Panel();
            btn_pesquisar = new Button();
            comboBox_sit = new ComboBox();
            txt_data_fim = new TextBox();
            txt_data_ini = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            statusStrip1 = new StatusStrip();
            stlEmpresa = new ToolStripStatusLabel();
            stlSW = new ToolStripStatusLabel();
            stlServidoBD = new ToolStripStatusLabel();
            stlDataComputador = new ToolStripStatusLabel();
            stlUsuario = new ToolStripStatusLabel();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_pesquisar);
            panel1.Controls.Add(comboBox_sit);
            panel1.Controls.Add(txt_data_fim);
            panel1.Controls.Add(txt_data_ini);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 76);
            panel1.TabIndex = 1;
            // 
            // btn_pesquisar
            // 
            btn_pesquisar.BackColor = SystemColors.ActiveCaption;
            btn_pesquisar.BackgroundImageLayout = ImageLayout.Stretch;
            btn_pesquisar.Font = new Font("Microsoft Sans Serif", 10.25F);
            btn_pesquisar.ForeColor = Color.Black;
            btn_pesquisar.Location = new Point(621, 28);
            btn_pesquisar.Name = "btn_pesquisar";
            btn_pesquisar.Size = new Size(149, 30);
            btn_pesquisar.TabIndex = 15;
            btn_pesquisar.Text = "Pesquisar";
            btn_pesquisar.UseVisualStyleBackColor = false;
            btn_pesquisar.Click += btn_pesquisar_Click;
            btn_pesquisar.KeyDown += ENTER_KeyDown_pesquisar;
            // 
            // comboBox_sit
            // 
            comboBox_sit.BackColor = SystemColors.Info;
            comboBox_sit.FormattingEnabled = true;
            comboBox_sit.Location = new Point(475, 35);
            comboBox_sit.Name = "comboBox_sit";
            comboBox_sit.Size = new Size(121, 23);
            comboBox_sit.TabIndex = 6;
            comboBox_sit.KeyDown += ENTER_KeyDown;
            comboBox_sit.Leave += cbxSituação_Leave;
            // 
            // txt_data_fim
            // 
            txt_data_fim.BackColor = SystemColors.Info;
            txt_data_fim.Location = new Point(344, 36);
            txt_data_fim.Name = "txt_data_fim";
            txt_data_fim.Size = new Size(100, 23);
            txt_data_fim.TabIndex = 5;
            txt_data_fim.KeyDown += ENTER_KeyDown;
            txt_data_fim.Validating += txtDataFim_Validating;
            // 
            // txt_data_ini
            // 
            txt_data_ini.BackColor = SystemColors.Info;
            txt_data_ini.Location = new Point(215, 36);
            txt_data_ini.Name = "txt_data_ini";
            txt_data_ini.Size = new Size(100, 23);
            txt_data_ini.TabIndex = 4;
            txt_data_ini.KeyDown += ENTER_KeyDown;
            txt_data_ini.Validating += txtDataInicio_Validating;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(475, 17);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 3;
            label3.Text = "Situação";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(344, 18);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 2;
            label2.Text = "Data Fim";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(215, 18);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 5;
            label1.Text = "Data Inicio";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(173, 52);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = SystemColors.Control;
            statusStrip1.Font = new Font("Segoe UI", 9F);
            statusStrip1.Items.AddRange(new ToolStripItem[] { stlEmpresa, stlSW, stlServidoBD, stlDataComputador, stlUsuario });
            statusStrip1.Location = new Point(0, 426);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 24);
            statusStrip1.TabIndex = 24;
            statusStrip1.Text = "statusStrip1";
            // 
            // stlEmpresa
            // 
            stlEmpresa.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            stlEmpresa.BorderStyle = Border3DStyle.SunkenOuter;
            stlEmpresa.Name = "stlEmpresa";
            stlEmpresa.Size = new Size(56, 19);
            stlEmpresa.Text = "Empresa";
            // 
            // stlSW
            // 
            stlSW.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            stlSW.BorderStyle = Border3DStyle.SunkenOuter;
            stlSW.Name = "stlSW";
            stlSW.Size = new Size(121, 19);
            stlSW.Text = "Software Informática";
            // 
            // stlServidoBD
            // 
            stlServidoBD.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            stlServidoBD.BorderStyle = Border3DStyle.SunkenOuter;
            stlServidoBD.Name = "stlServidoBD";
            stlServidoBD.Size = new Size(148, 19);
            stlServidoBD.Text = "Servidor + BancoDeDados";
            // 
            // stlDataComputador
            // 
            stlDataComputador.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            stlDataComputador.BorderStyle = Border3DStyle.SunkenOuter;
            stlDataComputador.Name = "stlDataComputador";
            stlDataComputador.Size = new Size(123, 19);
            stlDataComputador.Text = "Data do Computador";
            // 
            // stlUsuario
            // 
            stlUsuario.Name = "stlUsuario";
            stlUsuario.Size = new Size(46, 19);
            stlUsuario.Text = "usuario";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 76);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(800, 350);
            dataGridView1.TabIndex = 3;
            // 
            // Painel_devolucao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Painel_devolucao";
            Text = "Painel_devolucao";
            WindowState = FormWindowState.Maximized;
            Load += Painel_devolucao_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private TextBox txt_data_fim;
        private TextBox txt_data_ini;
        private Label label3;
        private ComboBox comboBox_sit;
        private Button btn_pesquisar;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel stlEmpresa;
        private ToolStripStatusLabel stlSW;
        private ToolStripStatusLabel stlServidoBD;
        private ToolStripStatusLabel stlDataComputador;
        private DataGridView dataGridView1;
        private ToolStripStatusLabel stlUsuario;
    }
}