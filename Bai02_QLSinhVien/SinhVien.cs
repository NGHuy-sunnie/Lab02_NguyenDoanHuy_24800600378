using System;
using System.Collections.Generic;
using System.Text;

namespace Bai02_QLSinhVien
{
    internal class SinhVien
    {
        public string masv { get; set; } = "";
        public string hoten { get; set; } = "";
        public DateTime ngaysinh { get; set; }
        public string khoa { get; set; } = "";
        public string gioitinh { get; set; } = "";
        public double? dtb { get; set; }
    }
}
