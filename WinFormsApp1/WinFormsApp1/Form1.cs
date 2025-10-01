namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Simpan harga sementara
        private int hargaSatuan = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void cmJenisBus_SelectedIndexChanged(object sender, EventArgs e)
        {
            HitungHarga();
        }

        private void cmbRute_SelectedIndexChanged(object sender, EventArgs e)
        {
            HitungHarga();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Isi Jenis Bus
            cmJenisBus.Items.Add("Sinar Jaya");
            cmJenisBus.Items.Add("Sugeng Rahayu");
            cmJenisBus.Items.Add("Rosalia Indah");

            // Isi Rute
            cmbRute.Items.Add("Jakarta - Purwokerto");
            cmbRute.Items.Add("Solo - Purwokerto");
            cmbRute.Items.Add("Jogja - Purwokerto");
            cmbRute.Items.Add("Surabaya - Purwokerto");
        }

        private void txtHargaTiket_TextChanged(object sender, EventArgs e)
        {
            // Tidak perlu diisi, karena otomatis
        }

        private void numTiket_ValueChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        // Fungsi untuk hitung harga berdasarkan Bus + Rute
        private void HitungHarga()
        {
            if (cmJenisBus.SelectedItem == null || cmbRute.SelectedItem == null) return;

            string bus = cmJenisBus.SelectedItem.ToString();
            string rute = cmbRute.SelectedItem.ToString();

            // Default harga
            hargaSatuan = 0;

            if (bus == "Sinar Jaya")
            {
                if (rute == "Jakarta - Purwokerto") hargaSatuan = 150000;
                else if (rute == "Solo - Purwokerto") hargaSatuan = 120000;
                else if (rute == "Jogja - Purwokerto") hargaSatuan = 100000;
                else if (rute == "Surabaya - Purwokerto") hargaSatuan = 180000;
            }
            else if (bus == "Sugeng Rahayu")
            {
                if (rute == "Jakarta - Purwokerto") hargaSatuan = 160000;
                else if (rute == "Solo - Purwokerto") hargaSatuan = 110000;
                else if (rute == "Jogja - Purwokerto") hargaSatuan = 90000;
                else if (rute == "Surabaya - Purwokerto") hargaSatuan = 175000;
            }
            else if (bus == "Rosalia Indah")
            {
                if (rute == "Jakarta - Purwokerto") hargaSatuan = 170000;
                else if (rute == "Solo - Purwokerto") hargaSatuan = 125000;
                else if (rute == "Jogja - Purwokerto") hargaSatuan = 95000;
                else if (rute == "Surabaya - Purwokerto") hargaSatuan = 185000;
            }

            // Tampilkan harga satuan di textbox
            txtHargaTiket.Text = hargaSatuan.ToString("N0");

            // Hitung total jika jumlah tiket sudah dipilih
            HitungTotal();
        }

        // Fungsi hitung total harga sesuai jumlah tiket
        private void HitungTotal()
        {
            int jumlahTiket = (int)numTiket.Value;
            int total = hargaSatuan * jumlahTiket;
            txtHargaTiket.Text = total.ToString("N0");
            textBoxtotal.Text = total.ToString("N0");
        }

        private void textBoxtotal_TextChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        private void textBoxbayar_TextChanged(object sender, EventArgs e)
        {
            // Pastikan total sudah ada
            if (string.IsNullOrWhiteSpace(textBoxtotal.Text)) return;

            // Coba konversi input bayar ke angka
            if (int.TryParse(textBoxbayar.Text, out int bayar))
            {
                // Ambil total dari textbox (hapus koma/titik dulu biar aman)
                int total = int.Parse(textBoxtotal.Text.Replace(".", "").Replace(",", ""));

                // Hitung kembalian
                int kembali = bayar - total;

                // Tampilkan ke textbox kembalian
                textBoxkembali.Text = kembali.ToString("N0");
            }
            else
            {
                // Kalau input bukan angka, kosongkan kembalian
                textBoxkembali.Text = "";
            }
        }


        private void textBoxkembali_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            // Ambil data
            string bus = cmJenisBus.SelectedItem?.ToString() ?? "-";
            string rute = cmbRute.SelectedItem?.ToString() ?? "-";
            int jumlahTiket = (int)numTiket.Value;
            string harga = hargaSatuan.ToString("N0");
            string total = textBoxtotal.Text;
            string bayar = textBoxbayar.Text;
            string kembali = textBoxkembali.Text;

            // Susun struk
            string struk = "========== STRUK PEMBELIAN ==========\n" +
                           $"Jenis Bus   : {bus}\n" +
                           $"Rute        : {rute}\n" +
                           $"Jumlah Tiket: {jumlahTiket}\n" +
                           $"Harga Satuan: Rp {harga}\n" +
                           $"Total Harga : Rp {total}\n" +
                           $"Bayar       : Rp {bayar}\n" +
                           $"Kembali     : Rp {kembali}\n" +
                           "====================================\n" +
                           "  Terima kasih telah membeli tiket!\n";

            // Tampilkan struk
            MessageBox.Show(struk, "Struk Pembelian", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Reset combobox
            cmJenisBus.SelectedIndex = -1;
            cmbRute.SelectedIndex = -1;

            // Reset textbox
            txtHargaTiket.Clear();
            textBoxtotal.Clear();
            textBoxbayar.Clear();
            textBoxkembali.Clear();

            // Reset numericUpDown
            numTiket.Value = 0;

            // Reset harga satuan
            hargaSatuan = 0;
        }

    }
}
