using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLySinhVienNhom3
{
    public partial class QLSinhVien : System.Web.UI.Page
    {
        QLSinhVienEntities db = new QLSinhVienEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddkhoa.DataSource = db.Khoa.ToList();
                ddkhoa.DataTextField = "TenKhoa";
                ddkhoa.DataValueField = "MaKhoa";
                ddkhoa.DataBind();

                TaiDanhSachLop(ddkhoa.SelectedValue);
                TaiDanhSachSV(ddkhoa.SelectedValue);
            }
        }
        
        private void TaiDanhSachSV(String maKhoa)
        {
            var danhsach = (from sv in db.SinhVien
                            select new
                            {
                                sv.MaSV,
                                sv.HoTen,
                                sv.NgaySinh,
                                khoa = sv.Lop.Khoa.TenKhoa,
                                tenLop = sv.Lop.TenLop,
                                sv.Email,
                                sv.DiaChi,
                            }).ToList();
            gvsinhvien.DataSource = danhsach;
            gvsinhvien.DataBind();
        }

        protected void ddkhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSachLop(ddkhoa.SelectedValue);
        }
        private void TaiDanhSachLop(string maKhoa)
        {
            ddlop.DataSource = db.Lop.Where(l => l.MaKhoa == maKhoa).ToList();
            ddlop.DataTextField = "TenLop";
            ddlop.DataTextField = "MaLop";
            ddlop.DataBind();
        }

        protected void gvsinhvien_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Style["cursor"] = "pointer";
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            foreach (GridViewRow row in gvsinhvien.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onclick"] =
                        Page.ClientScript.GetPostBackClientHyperlink(
                            gvsinhvien,
                            "Select$" + row.RowIndex,
                            true
                        );
                }
            }
            base.Render(writer);
        }

        protected void btnthem_Click(object sender, EventArgs e)
        {
            var masv = db.SinhVien.Find(txtmasv.Text.Trim());
            if (masv != null)
            {
                lblthongbao.Text = "ma sv das ton tai";
                return;
            }

            SinhVien sv = new SinhVien();
            sv.MaSV = txtmasv.Text.Trim();
            sv.HoTen = txthoten.Text.Trim();
            sv.NgaySinh = DateTime.Parse(txtngaysinh.Text.Trim());
            sv.DiaChi = txtdiachi.Text.Trim();
            sv.MaLop = ddlop.SelectedValue;
            sv.Email = txtemail.Text.Trim();
            db.SinhVien.Add(sv);
            db.SaveChanges();
            TaiDanhSachSV(ddkhoa.SelectedValue);
            lblthongbao.Text = "Them thanh cong";
        }

        protected void btnsua_Click(object sender, EventArgs e)
        {
            var sv = db.SinhVien.Find(txtmasv.Text.Trim());
            if (sv != null)
            {
                sv.HoTen = txthoten.Text.Trim();
                sv.NgaySinh = DateTime.Parse(txtngaysinh.Text.Trim());
                sv.DiaChi = txtdiachi.Text.Trim();
                sv.MaLop = ddlop.SelectedValue;
                sv.Email = txtemail.Text.Trim();

                db.SaveChanges();
                TaiDanhSachSV(ddkhoa.SelectedValue);
                lblthongbao.Text = "Sua thanh cong";
            }
            else
            {
                lblthongbao.Text = "Khong thay sinh vien de sua";
            }
        }

        protected void btnxoa_Click(object sender, EventArgs e)
        {
            var sv = db.SinhVien.Find(txtmasv.Text.Trim());
            if (sv != null)
            {
                db.SinhVien.Remove(sv);
                db.SaveChanges();
                lblthongbao.Text = "Xoa thanh cong";
            }
            else
            {
                lblthongbao.Text = "Khong tim thay sv de xoa";
            }
            TaiDanhSachSV(ddkhoa.SelectedValue);
        }

        protected void btnlammoi_Click(object sender, EventArgs e)
        {
            txtmasv.Text = "";
            txthoten.Text = "";
            txtemail.Text = "";
            txtdiachi.Text = "";
            txtngaysinh.Text = "";
            lblthongbao.Text = "";
            ddkhoa.SelectedIndex = 0;
            TaiDanhSachLop(ddkhoa.SelectedValue);
            txtmasv.Focus();
        }
        protected void gvsinhvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            string masv = HttpUtility.HtmlDecode(gvsinhvien.SelectedRow.Cells[0].Text).Trim();
            var sv = db.SinhVien.Find(masv);
            if (sv == null) return;

            txtmasv.Text = sv.MaSV;
            txthoten.Text = sv.HoTen;
            txtngaysinh.Text = sv.NgaySinh.ToString("yyyy-MM-dd"); // chỉnh định dạng cho khớp TextBox của bạn
            txtemail.Text = sv.Email;
            txtdiachi.Text = sv.DiaChi;

            ddkhoa.SelectedValue = sv.Lop.MaKhoa;
            TaiDanhSachLop(sv.Lop.MaKhoa);
            ddlop.SelectedValue = sv.MaLop;
        }
    }
}