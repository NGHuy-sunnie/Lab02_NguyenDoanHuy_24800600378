namespace Bai00_ThongTinCaNhan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show(
                "Vui lòng nhập họ tên!",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            // 2. Lấy giới tính từ RadioButton
            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            // 3. Tính tuổi từ DateTimePicker
            int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;
            // 4. Gom các sở thích đã chọn từ CheckBox
            List<string> soThich = new List<string>();
            if (chkGame.Checked) soThich.Add("Game");
            if (chkTheThao.Checked) soThich.Add("Thể thao");
            if (chkAmNhac.Checked) soThich.Add("Âm nhạc");
            string chuoiSoThich = soThich.Count > 0
            ? string.Join(", ", soThich)
            : "chưa chọn sở thích nào";
            // 5. Hiển thị kết quả tổng hợp
            lblKetQua.Text = $"Xin chào:  {txtHoTen.Text}, {tuoi} tuổi , {gioiTinh}.\n" +
            $"Sở thích: {chuoiSoThich}";
        }
    }
}
