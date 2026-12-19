using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KasirRestoran;

public class MainForm : Form
{
    private readonly Color navy = Color.FromArgb(20, 39, 66);
    private readonly Color navyLight = Color.FromArgb(31, 56, 88);
    private readonly Color gold = Color.FromArgb(218, 171, 75);
    private readonly Color canvas = Color.FromArgb(244, 246, 250);
    private readonly Color ink = Color.FromArgb(37, 48, 65);
    private readonly (string Nama, decimal Harga, string Kategori, string Emoji)[] menu =
    {
        ("Nasi Goreng", 18000, "Makanan", "🍛"),
        ("Mie Goreng", 16000, "Makanan", "🍜"),
        ("Ayam Geprek", 22000, "Makanan", "🍗"),
        ("Soto Ayam", 20000, "Makanan", "🍲"),
        ("Es Teh", 5000, "Minuman", "🧋"),
        ("Jus Jeruk", 8000, "Minuman", "🍊"),
        ("Air Mineral", 4000, "Minuman", "💧"),
        ("Kopi", 7000, "Minuman", "☕")
    };

    private readonly Panel content = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtPelanggan = new();
    private readonly TextBox txtBayar = new();
    private readonly Label lblTotal = new();
    private readonly Label lblKembali = new();
    private readonly Label lblStatus = new();
    private readonly NumericUpDown nudJumlah = new();
    private decimal total;
    private string currentPage = "Transaksi";

    public MainForm()
    {
        Text = "Kasir Restoran | Sistem Point of Sale";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 720);
        MinimumSize = new Size(1100, 650);
        BackColor = canvas;
        Font = new Font("Segoe UI", 9F);
        BuildShell();
        ShowPage("Transaksi");
    }

    private void BuildShell()
    {
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 218, BackColor = navy };
        var brand = new Panel { Dock = DockStyle.Top, Height = 112, Padding = new Padding(20, 18, 12, 8) };
        brand.Controls.Add(new Label { Text = "◆  DAPUR KITA", ForeColor = gold, Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true, Location = new Point(17, 20) });
        brand.Controls.Add(new Label { Text = "RESTAURANT POS", ForeColor = Color.FromArgb(190, 202, 218), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(20, 52) });
        sidebar.Controls.Add(brand);

        var nav = new Panel { Dock = DockStyle.Top, Height = 230, Padding = new Padding(12, 8, 12, 8) };
        AddNav(nav, "▦   Dashboard", "Dashboard", 8);
        AddNav(nav, "▣   Transaksi", "Transaksi", 58);
        AddNav(nav, "☷   Daftar Menu", "Daftar Menu", 108);
        AddNav(nav, "ⓘ   Tentang", "Tentang", 158);
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(new Label { Text = "PROJECT UTS\nPemrograman Visual\nUniversitas Siber Asia", Dock = DockStyle.Bottom, Height = 76, Padding = new Padding(18, 12, 8, 8), ForeColor = Color.FromArgb(170, 184, 202), Font = new Font("Segoe UI", 8) });
        Controls.Add(sidebar);

        var top = new Panel { Dock = DockStyle.Top, Height = 66, BackColor = Color.White, Padding = new Padding(26, 0, 24, 0) };
        top.Controls.Add(new Label { Text = "Sistem Kasir Restoran", AutoSize = true, Location = new Point(25, 21), ForeColor = ink, Font = new Font("Segoe UI", 15, FontStyle.Bold) });
        var date = new Label { Text = DateTime.Now.ToString("dddd, dd MMMM yyyy"), AutoSize = true, ForeColor = Color.FromArgb(115, 125, 140), Location = new Point(780, 25), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        top.Controls.Add(date);
        Controls.Add(top);

        // Add the fill panel first so docked sidebar and header reserve
        // their space instead of covering the left side of the content.
        content.Dock = DockStyle.Fill;
        content.BackColor = canvas;
        content.AutoScroll = true;
        content.Padding = new Padding(25, 20, 25, 20);

        Controls.Add(content);
        Controls.Add(top);
        Controls.Add(sidebar);

        // Do not call BringToFront here: changing z-order after docking
        // can make the fill panel extend underneath the sidebar.
        PerformLayout();
    }

    private void AddNav(Panel parent, string caption, string page, int y)
    {
        var b = new Button { Text = caption, Tag = page, Location = new Point(0, y), Size = new Size(178, 42), FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.White, BackColor = page == "Transaksi" ? navyLight : navy, Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0;
        b.Click += (_, _) => ShowPage(page);
        parent.Controls.Add(b);
    }

    private void ShowPage(string page)
    {
        currentPage = page;
        content.Controls.Clear();
        if (page == "Transaksi") BuildTransactionPage();
        else if (page == "Dashboard") BuildDashboardPage();
        else if (page == "Daftar Menu") BuildMenuPage();
        else BuildAboutPage();
    }

    private Label Heading(string text, string sub)
    {
        var h = new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = ink, Location = new Point(0, 0) };
        content.Controls.Add(h);
        var s = new Label { Text = sub, AutoSize = true, Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(115, 125, 140), Location = new Point(2, 38) };
        content.Controls.Add(s);
        return h;
    }

    private void BuildTransactionPage()
    {
        Heading("Transaksi Penjualan", "Pilih menu, masukkan jumlah, lalu proses pembayaran pelanggan.");
        var customer = Card(0, 72, 980, 72);
        customer.Controls.Add(MakeLabel("NAMA PELANGGAN", 18, 13, true));
        txtPelanggan.SetBounds(18, 36, 285, 27); StyleTextBox(txtPelanggan); customer.Controls.Add(txtPelanggan);
        customer.Controls.Add(MakeLabel("JUMLAH", 330, 13, true));
        nudJumlah.SetBounds(330, 36, 100, 27); nudJumlah.Minimum = 1; nudJumlah.Maximum = 99; nudJumlah.Value = 1; customer.Controls.Add(nudJumlah);
        customer.Controls.Add(MakeLabel("PILIH MENU DI KARTU BERIKUT", 465, 42, true));

        var menuPanel = Card(0, 160, 590, 390);
        menuPanel.Controls.Add(MakeLabel("Menu Favorit", 18, 15, false, 13));
        var cards = new FlowLayoutPanel { Location = new Point(14, 48), Size = new Size(560, 325), AutoScroll = true, BackColor = Color.White, WrapContents = true };
        foreach (var item in menu)
        {
            var card = new Panel { Size = new Size(185, 135), BackColor = Color.FromArgb(248, 249, 252), Margin = new Padding(5), BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(new Label { Text = item.Emoji, Font = new Font("Segoe UI Emoji", 25), AutoSize = true, Location = new Point(12, 8) });
            card.Controls.Add(new Label { Text = item.Nama, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = ink, AutoSize = true, Location = new Point(12, 55) });
            card.Controls.Add(new Label { Text = "Rp " + item.Harga.ToString("N0"), Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(105, 115, 130), AutoSize = true, Location = new Point(12, 78) });
            var add = SmallButton("+ Tambah", 105, 96, 72);
            add.Click += (_, _) => AddOrder(item.Nama);
            card.Controls.Add(add);
            cards.Controls.Add(card);
        }
        menuPanel.Controls.Add(cards);

        var orderPanel = Card(610, 160, 370, 390);
        orderPanel.Controls.Add(MakeLabel("Keranjang Pesanan", 16, 15, false, 13));
        grid.SetBounds(14, 48, 340, 235); grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.AllowUserToAddRows = false; grid.ReadOnly = true; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = true;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.RowHeadersVisible = false; grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.FixedSingle;
        grid.Columns.Clear(); grid.Columns.Add("Menu", "Menu"); grid.Columns.Add("Harga", "Harga"); grid.Columns.Add("Jumlah", "Qty"); grid.Columns.Add("Subtotal", "Subtotal");
        orderPanel.Controls.Add(grid);
        var remove = SmallButton("Hapus pilihan", 14, 300, 112); remove.Click += (_, _) => RemoveSelected(); orderPanel.Controls.Add(remove);
        var reset = SmallButton("Kosongkan", 136, 300, 100); reset.Click += (_, _) => ResetTransaction(); orderPanel.Controls.Add(reset);

        var payment = Card(0, 568, 980, 90);
        payment.Controls.Add(MakeLabel("TOTAL PEMBAYARAN", 18, 12, true));
        lblTotal.Text = "Rp 0"; lblTotal.Font = new Font("Segoe UI", 19, FontStyle.Bold); lblTotal.ForeColor = navy; lblTotal.SetBounds(18, 36, 220, 34); payment.Controls.Add(lblTotal);
        payment.Controls.Add(MakeLabel("UANG DITERIMA", 310, 12, true));
        txtBayar.SetBounds(310, 36, 175, 29); StyleTextBox(txtBayar); txtBayar.TextChanged += (_, _) => UpdateChange(); payment.Controls.Add(txtBayar);
        payment.Controls.Add(MakeLabel("KEMBALIAN", 525, 12, true));
        lblKembali.Text = "Rp 0"; lblKembali.Font = new Font("Segoe UI", 16, FontStyle.Bold); lblKembali.ForeColor = Color.FromArgb(35, 135, 100); lblKembali.SetBounds(525, 39, 190, 30); payment.Controls.Add(lblKembali);
        var finish = ActionButton("Selesaikan Transaksi", 735, 31, 220); finish.Click += (_, _) => FinishTransaction(); payment.Controls.Add(finish);
        lblStatus.Text = "Siap menerima pesanan"; lblStatus.SetBounds(18, 665, 600, 20); lblStatus.ForeColor = Color.FromArgb(110, 120, 135); content.Controls.Add(lblStatus);
    }

    private void BuildDashboardPage()
    {
        Heading("Dashboard", "Ringkasan aplikasi kasir restoran.");
        var a = Card(0, 90, 290, 145); a.Controls.Add(MakeLabel("TOTAL MENU", 20, 20, true)); a.Controls.Add(BigValue(menu.Length.ToString(), 20, 52)); a.Controls.Add(MakeLabel("Pilihan makanan dan minuman", 20, 105, false));
        var b = Card(310, 90, 290, 145); b.Controls.Add(MakeLabel("STATUS APLIKASI", 20, 20, true)); b.Controls.Add(BigValue("Aktif", 20, 52)); b.Controls.Add(MakeLabel("Siap digunakan untuk transaksi", 20, 105, false));
        var c = Card(620, 90, 290, 145); c.Controls.Add(MakeLabel("JENIS APLIKASI", 20, 20, true)); c.Controls.Add(BigValue("Desktop POS", 20, 52)); c.Controls.Add(MakeLabel("C# Windows Forms", 20, 105, false));
        var info = Card(0, 265, 930, 180); info.Controls.Add(MakeLabel("Selamat datang di Dapur Kita", 22, 22, false, 16));
        info.Controls.Add(new Label { Text = "Gunakan menu Transaksi untuk mencatat pesanan pelanggan.\nPilih Daftar Menu untuk melihat seluruh menu dan harga.\nProject ini dibuat sebagai tugas UTS mata kuliah Pemrograman Visual.", AutoSize = true, Location = new Point(22, 65), Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(95, 105, 120) });
    }

    private void BuildMenuPage()
    {
        Heading("Daftar Menu", "Daftar makanan dan minuman yang tersedia pada aplikasi.");
        var panel = Card(0, 85, 930, 500);
        var table = new DataGridView { Location = new Point(20, 22), Size = new Size(890, 450), ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
        table.Columns.Add("No", "No."); table.Columns.Add("Kategori", "Kategori"); table.Columns.Add("Menu", "Nama Menu"); table.Columns.Add("Harga", "Harga");
        int n = 1; foreach (var m in menu) table.Rows.Add(n++, m.Kategori, m.Nama, "Rp " + m.Harga.ToString("N0"));
        panel.Controls.Add(table);
    }

    private void BuildAboutPage()
    {
        Heading("Tentang Aplikasi", "Informasi singkat project UTS Pemrograman Visual.");
        var panel = Card(0, 90, 850, 360);
        panel.Controls.Add(MakeLabel("APLIKASI KASIR RESTORAN", 25, 25, false, 17));
        panel.Controls.Add(new Label { Text = "Aplikasi desktop untuk membantu pencatatan pesanan dan\nperhitungan pembayaran pada restoran sederhana.\n\nTeknologi:\n• Bahasa pemrograman C#\n• Windows Forms\n• .NET 8\n\nFitur utama:\n• Input pelanggan dan pesanan\n• Perhitungan total belanja\n• Pembayaran dan penghitungan kembalian\n• Pengelolaan daftar pesanan", AutoSize = true, Location = new Point(27, 75), Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(85, 98, 115) });
    }

    private Panel Card(int x, int y, int w, int h)
    {
        var p = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        content.Controls.Add(p); return p;
    }

    private Label MakeLabel(string text, int x, int y, bool small, int size = 9)
    {
        return new Label { Text = text, AutoSize = true, Location = new Point(x, y), ForeColor = small ? Color.FromArgb(120, 130, 145) : ink, Font = new Font("Segoe UI", size, small ? FontStyle.Bold : FontStyle.Bold) };
    }

    private Label BigValue(string text, int x, int y) => new() { Text = text, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = navy };

    private void StyleTextBox(TextBox box)
    {
        box.Font = new Font("Segoe UI", 10); box.BorderStyle = BorderStyle.FixedSingle; box.BackColor = Color.White;
    }

    private Button SmallButton(string text, int x, int y, int w)
    {
        var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, 28), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(235, 240, 247), ForeColor = navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 232); return b;
    }

    private Button ActionButton(string text, int x, int y, int w)
    {
        var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, 36), FlatStyle = FlatStyle.Flat, BackColor = navy, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; return b;
    }

    private void AddOrder(string name)
    {
        if (string.IsNullOrWhiteSpace(txtPelanggan.Text))
        {
            MessageBox.Show("Isi nama pelanggan terlebih dahulu.", "Data pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPelanggan.Focus(); return;
        }
        var item = menu.First(m => m.Nama == name);
        int qty = (int)nudJumlah.Value;
        var existing = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Cells["Menu"].Value?.ToString() == name);
        if (existing == null) grid.Rows.Add(name, item.Harga.ToString("N0"), qty, (item.Harga * qty).ToString("N0"));
        else
        {
            int newQty = Convert.ToInt32(existing.Cells["Jumlah"].Value) + qty;
            existing.Cells["Jumlah"].Value = newQty;
            existing.Cells["Subtotal"].Value = (item.Harga * newQty).ToString("N0");
        }
        Recalculate(); lblStatus.Text = name + " berhasil ditambahkan ke keranjang.";
    }

    private void RemoveSelected()
    {
        foreach (DataGridViewRow row in grid.SelectedRows) grid.Rows.Remove(row);
        Recalculate();
    }

    private void Recalculate()
    {
        total = 0;
        foreach (DataGridViewRow row in grid.Rows)
            total += decimal.Parse(row.Cells["Subtotal"].Value!.ToString()!);
        lblTotal.Text = "Rp " + total.ToString("N0"); UpdateChange();
    }

    private void UpdateChange()
    {
        if (decimal.TryParse(txtBayar.Text, out decimal paid)) lblKembali.Text = "Rp " + (paid - total).ToString("N0");
        else lblKembali.Text = "Rp 0";
    }

    private void ResetTransaction()
    {
        grid.Rows.Clear(); txtPelanggan.Clear(); txtBayar.Clear(); nudJumlah.Value = 1; total = 0;
        lblTotal.Text = "Rp 0"; lblKembali.Text = "Rp 0"; lblStatus.Text = "Keranjang dikosongkan.";
    }

    private void FinishTransaction()
    {
        if (string.IsNullOrWhiteSpace(txtPelanggan.Text) || grid.Rows.Count == 0)
        {
            MessageBox.Show("Isi nama pelanggan dan tambahkan minimal satu menu.", "Transaksi belum lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
        }
        if (!decimal.TryParse(txtBayar.Text, out decimal paid) || paid < total)
        {
            MessageBox.Show("Uang pembayaran tidak valid atau kurang dari total belanja.", "Pembayaran", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
        }
        string receipt = $"DAPUR KITA - BUKTI TRANSAKSI\nPelanggan: {txtPelanggan.Text}\nTanggal: {DateTime.Now:dd-MM-yyyy HH:mm}\n\n";
        foreach (DataGridViewRow row in grid.Rows)
            receipt += $"{row.Cells["Menu"].Value} x{row.Cells["Jumlah"].Value} = Rp {row.Cells["Subtotal"].Value}\n";
        receipt += $"\nTOTAL: Rp {total:N0}\nBAYAR: Rp {paid:N0}\nKEMBALI: Rp {paid-total:N0}\n\nTerima kasih telah berkunjung!";
        MessageBox.Show(receipt, "Transaksi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ResetTransaction();
    }
}
