Imports System.Data.SqlClient
Imports System.Configuration
Public Class F_QLKH
    '  Chuỗi kết nối từ App.config
    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("MyConnectionString").ConnectionString
    Private dt As DataTable

    ' Khi load form → hiển thị dữ liệu
    Private Sub F_QLKH_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Load_DuLieu()
    End Sub

    ' Hàm load dữ liệu từ SQL vào DataGridView
    Private Sub Load_DuLieu()
        Dim sql As String = "
            SELECT [MÃ KHÁCH HÀNG],[HỌ ĐỆM],[TÊN],[GIỚI TÍNH],
                   [NGÀY SINH],[SỐ ĐIỆN THOẠI],[ĐỊA CHỈ],
                   [MÃ SẢN PHẨM],[TÊN SẢN PHẨM],[SỐ LƯỢNG]
            FROM F_KHACHHANG"

        Using conn As New SqlConnection(connectionString)
            Using da As New SqlDataAdapter(sql, conn)
                dt = New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
        End Using
    End Sub

    ' Xóa dữ liệu trên form
    Private Sub ClearForm()
        TxtMaKH.Clear()
        TxtHoDem.Clear()
        TxtTen.Clear()
        CboGioiTinh.SelectedIndex = -1
        DtpNgaySinh.Value = DateTime.Now
        TxtDienThoai.Clear()
        TxtDiaChi.Clear()
        TxtMaSP.Clear()
        TxtTenSP.Clear()
        TxtSoLuong.Clear()
        TxtMaKH.Focus()
    End Sub

    ' Thêm khách hàng
    Private Sub BtnThem_Click(sender As Object, e As EventArgs) Handles BtnThem.Click
        Try
            Dim sql As String = "INSERT INTO F_KHACHHANG
                ([MÃ KHÁCH HÀNG],[HỌ ĐỆM],[TÊN],[GIỚI TÍNH],[NGÀY SINH],
                 [SỐ ĐIỆN THOẠI],[ĐỊA CHỈ],[MÃ SẢN PHẨM],[TÊN SẢN PHẨM],[SỐ LƯỢNG])
                VALUES (@MaKH,@HoDem,@Ten,@GioiTinh,@NgaySinh,
                        @SDT,@DiaChi,@MaSP,@TenSP,@SoLuong)"

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", TxtMaKH.Text)
                    cmd.Parameters.AddWithValue("@HoDem", TxtHoDem.Text)
                    cmd.Parameters.AddWithValue("@Ten", TxtTen.Text)
                    cmd.Parameters.AddWithValue("@GioiTinh", CboGioiTinh.Text)
                    cmd.Parameters.AddWithValue("@NgaySinh", DtpNgaySinh.Value)
                    cmd.Parameters.AddWithValue("@SDT", TxtDienThoai.Text)
                    cmd.Parameters.AddWithValue("@DiaChi", TxtDiaChi.Text)
                    cmd.Parameters.AddWithValue("@MaSP", TxtMaSP.Text)
                    cmd.Parameters.AddWithValue("@TenSP", TxtTenSP.Text)
                    cmd.Parameters.AddWithValue("@SoLuong", TxtSoLuong.Text)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Thêm khách hàng thành công!")
            Load_DuLieu()
            ClearForm()

        Catch ex As Exception
            MessageBox.Show("Lỗi thêm khách hàng: " & ex.Message)
        End Try
    End Sub

    ' Sửa khách hàng
    Private Sub BtnSua_Click(sender As Object, e As EventArgs) Handles BtnSua.Click
        Try
            Dim sql As String = "UPDATE F_KHACHHANG SET
                [HỌ ĐỆM] = @HoDem,
                [TÊN] = @Ten,
                [GIỚI TÍNH] = @GioiTinh,
                [NGÀY SINH] = @NgaySinh,
                [SỐ ĐIỆN THOẠI] = @SDT,
                [ĐỊA CHỈ] = @DiaChi,
                [MÃ SẢN PHẨM] = @MaSP,
                [TÊN SẢN PHẨM] = @TenSP,
                [SỐ LƯỢNG] = @SoLuong
                WHERE [MÃ KHÁCH HÀNG] = @MaKH"

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", TxtMaKH.Text)
                    cmd.Parameters.AddWithValue("@HoDem", TxtHoDem.Text)
                    cmd.Parameters.AddWithValue("@Ten", TxtTen.Text)
                    cmd.Parameters.AddWithValue("@GioiTinh", CboGioiTinh.Text)
                    cmd.Parameters.AddWithValue("@NgaySinh", DtpNgaySinh.Value)
                    cmd.Parameters.AddWithValue("@SDT", TxtDienThoai.Text)
                    cmd.Parameters.AddWithValue("@DiaChi", TxtDiaChi.Text)
                    cmd.Parameters.AddWithValue("@MaSP", TxtMaSP.Text)
                    cmd.Parameters.AddWithValue("@TenSP", TxtTenSP.Text)
                    cmd.Parameters.AddWithValue("@SoLuong", TxtSoLuong.Text)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Sửa thông tin thành công!")
            Load_DuLieu()

        Catch ex As Exception
            MessageBox.Show("Lỗi sửa khách hàng: " & ex.Message)
        End Try
    End Sub

    ' Xóa khách hàng
    Private Sub BtnXoa_Click(sender As Object, e As EventArgs) Handles BtnXoa.Click
        Try
            Dim sql As String = "DELETE FROM F_KHACHHANG WHERE [MÃ KHÁCH HÀNG] = @MaKH"

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", TxtMaKH.Text)

                    conn.Open()
                    If cmd.ExecuteNonQuery() > 0 Then
                        MessageBox.Show("Xóa khách hàng thành công!")
                    Else
                        MessageBox.Show("Không tìm thấy khách hàng để xóa.")
                    End If
                End Using
            End Using

            Load_DuLieu()
            ClearForm()

        Catch ex As Exception
            MessageBox.Show("Lỗi xóa khách hàng: " & ex.Message)
        End Try
    End Sub

    ' Tìm kiếm khách hàng theo Mã KH
    Private Sub BtnTimKiem_Click(sender As Object, e As EventArgs) Handles BtnTimKiem.Click
        Dim maKhachHang As String = InputBox("Nhập mã khách hàng cần tìm:", "Tìm Kiếm")

        If maKhachHang.Trim() = "" Then Exit Sub

        Dim sql As String = "SELECT * FROM F_KHACHHANG WHERE [MÃ KHÁCH HÀNG] = @MaKH"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaKH", maKhachHang)

                Using da As New SqlDataAdapter(cmd)
                    Dim tbl As New DataTable()
                    da.Fill(tbl)

                    If tbl.Rows.Count > 0 Then
                        DataGridView1.DataSource = tbl
                    Else
                        MessageBox.Show("Không tìm thấy khách hàng.")
                    End If
                End Using
            End Using
        End Using
    End Sub

    ' Khi click vào DataGridView → hiển thị thông tin lên textbox
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            TxtMaKH.Text = row.Cells("MÃ KHÁCH HÀNG").Value.ToString()
            TxtHoDem.Text = row.Cells("HỌ ĐỆM").Value.ToString()
            TxtTen.Text = row.Cells("TÊN").Value.ToString()
            CboGioiTinh.Text = row.Cells("GIỚI TÍNH").Value.ToString()
            DtpNgaySinh.Value = Convert.ToDateTime(row.Cells("NGÀY SINH").Value)
            TxtDienThoai.Text = row.Cells("SỐ ĐIỆN THOẠI").Value.ToString()
            TxtDiaChi.Text = row.Cells("ĐỊA CHỈ").Value.ToString()
            TxtMaSP.Text = row.Cells("MÃ SẢN PHẨM").Value.ToString()
            TxtTenSP.Text = row.Cells("TÊN SẢN PHẨM").Value.ToString()
            TxtSoLuong.Text = row.Cells("SỐ LƯỢNG").Value.ToString()
        End If
    End Sub

    Private Sub BntThoat_Click(sender As Object, e As EventArgs) Handles BntThoat.Click
        Dim result As DialogResult = MessageBox.Show("Bạn có chắc chắn muốn thoát không?",
                                                "Xác nhận thoát",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
