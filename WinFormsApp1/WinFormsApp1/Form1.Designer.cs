namespace WinFormsApp1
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
            btnProses = new Button();
            btnClear = new Button();
            lbkembali = new Label();
            lbbayar = new Label();
            lbtotal = new Label();
            textBoxtotal = new TextBox();
            textBoxkembali = new TextBox();
            textBoxbayar = new TextBox();
            txtHargaTiket = new TextBox();
            numTiket = new NumericUpDown();
            lbJumlahTiket = new Label();
            cmbRute = new ComboBox();
            cmJenisBus = new ComboBox();
            lbRuteBus = new Label();
            lbJenisBus = new Label();
            grupBox2 = new GroupBox();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)numTiket).BeginInit();
            grupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnProses
            // 
            btnProses.Location = new Point(321, 437);
            btnProses.Name = "btnProses";
            btnProses.Size = new Size(94, 29);
            btnProses.TabIndex = 9;
            btnProses.Text = "Proses";
            btnProses.Click += btnProses_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(188, 437);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;
            // 
            // lbkembali
            // 
            lbkembali.AutoSize = true;
            lbkembali.Location = new Point(645, 396);
            lbkembali.Name = "lbkembali";
            lbkembali.Size = new Size(64, 20);
            lbkembali.TabIndex = 12;
            lbkembali.Text = "Kembali";
            // 
            // lbbayar
            // 
            lbbayar.AutoSize = true;
            lbbayar.Location = new Point(663, 338);
            lbbayar.Name = "lbbayar";
            lbbayar.Size = new Size(46, 20);
            lbbayar.TabIndex = 13;
            lbbayar.Text = "Bayar";
            // 
            // lbtotal
            // 
            lbtotal.AutoSize = true;
            lbtotal.Location = new Point(663, 287);
            lbtotal.Name = "lbtotal";
            lbtotal.Size = new Size(42, 20);
            lbtotal.TabIndex = 14;
            lbtotal.Text = "Total";
            // 
            // textBoxtotal
            // 
            textBoxtotal.Location = new Point(742, 284);
            textBoxtotal.Name = "textBoxtotal";
            textBoxtotal.Size = new Size(125, 27);
            textBoxtotal.TabIndex = 15;
            textBoxtotal.TextChanged += textBoxtotal_TextChanged;
            // 
            // textBoxkembali
            // 
            textBoxkembali.Location = new Point(742, 393);
            textBoxkembali.Name = "textBoxkembali";
            textBoxkembali.Size = new Size(125, 27);
            textBoxkembali.TabIndex = 16;
            textBoxkembali.TextChanged += textBoxkembali_TextChanged;
            // 
            // textBoxbayar
            // 
            textBoxbayar.Location = new Point(742, 338);
            textBoxbayar.Name = "textBoxbayar";
            textBoxbayar.Size = new Size(125, 27);
            textBoxbayar.TabIndex = 17;
            textBoxbayar.TextChanged += textBoxbayar_TextChanged;
            // 
            // txtHargaTiket
            // 
            txtHargaTiket.Location = new Point(79, 43);
            txtHargaTiket.Name = "txtHargaTiket";
            txtHargaTiket.Size = new Size(155, 27);
            txtHargaTiket.TabIndex = 1;
            txtHargaTiket.TextChanged += txtHargaTiket_TextChanged;
            // 
            // numTiket
            // 
            numTiket.Location = new Point(160, 159);
            numTiket.Name = "numTiket";
            numTiket.Size = new Size(151, 27);
            numTiket.TabIndex = 7;
            numTiket.ValueChanged += numTiket_ValueChanged;
            // 
            // lbJumlahTiket
            // 
            lbJumlahTiket.AutoSize = true;
            lbJumlahTiket.Location = new Point(34, 161);
            lbJumlahTiket.Name = "lbJumlahTiket";
            lbJumlahTiket.Size = new Size(91, 20);
            lbJumlahTiket.TabIndex = 6;
            lbJumlahTiket.Text = "Jumlah Tiket";
            // 
            // cmbRute
            // 
            cmbRute.Location = new Point(160, 106);
            cmbRute.Name = "cmbRute";
            cmbRute.Size = new Size(151, 28);
            cmbRute.TabIndex = 2;
            cmbRute.SelectedIndexChanged += cmbRute_SelectedIndexChanged;
            // 
            // cmJenisBus
            // 
            cmJenisBus.Location = new Point(160, 50);
            cmJenisBus.Name = "cmJenisBus";
            cmJenisBus.Size = new Size(151, 28);
            cmJenisBus.TabIndex = 3;
            cmJenisBus.SelectedIndexChanged += cmJenisBus_SelectedIndexChanged;
            // 
            // lbRuteBus
            // 
            lbRuteBus.AutoSize = true;
            lbRuteBus.Location = new Point(49, 110);
            lbRuteBus.Name = "lbRuteBus";
            lbRuteBus.Size = new Size(66, 20);
            lbRuteBus.TabIndex = 4;
            lbRuteBus.Text = "Rute Bus";
            // 
            // lbJenisBus
            // 
            lbJenisBus.AutoSize = true;
            lbJenisBus.Location = new Point(48, 53);
            lbJenisBus.Name = "lbJenisBus";
            lbJenisBus.Size = new Size(67, 20);
            lbJenisBus.TabIndex = 5;
            lbJenisBus.Text = "Jenis Bus";
            // 
            // grupBox2
            // 
            grupBox2.Controls.Add(txtHargaTiket);
            grupBox2.Location = new Point(628, 85);
            grupBox2.Name = "grupBox2";
            grupBox2.Size = new Size(300, 106);
            grupBox2.TabIndex = 18;
            grupBox2.TabStop = false;
            grupBox2.Text = "Harga Tiket";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numTiket);
            groupBox1.Controls.Add(lbJumlahTiket);
            groupBox1.Controls.Add(cmbRute);
            groupBox1.Controls.Add(cmJenisBus);
            groupBox1.Controls.Add(lbRuteBus);
            groupBox1.Controls.Add(lbJenisBus);
            groupBox1.Location = new Point(139, 85);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(437, 210);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bus Dan Rute";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1066, 551);
            Controls.Add(btnProses);
            Controls.Add(btnClear);
            Controls.Add(lbkembali);
            Controls.Add(lbbayar);
            Controls.Add(lbtotal);
            Controls.Add(textBoxtotal);
            Controls.Add(textBoxkembali);
            Controls.Add(textBoxbayar);
            Controls.Add(grupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numTiket).EndInit();
            grupBox2.ResumeLayout(false);
            grupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProses;
        private Button btnClear;
        private Label lbkembali;
        private Label lbbayar;
        private Label lbtotal;
        private TextBox textBoxtotal;
        private TextBox textBoxkembali;
        private TextBox textBoxbayar;
        private TextBox txtHargaTiket;
        private NumericUpDown numTiket;
        private Label lbJumlahTiket;
        private ComboBox cmbRute;
        private ComboBox cmJenisBus;
        private Label lbRuteBus;
        private Label lbJenisBus;
        private GroupBox grupBox2;
        private GroupBox groupBox1;
    }
}
