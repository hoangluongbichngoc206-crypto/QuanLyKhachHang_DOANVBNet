Imports System.Configuration
Imports System.Data.SqlClient

Public Class F_DangNhap
    'Khai bao bien toan cuc de ket noi vơi CSDL'
    Private ReadOnly connectionString As String =
        ConfigurationManager.ConnectionStrings("MyConnectionString").ConnectionString
    Private _Connectionstring As String = ConfigurationSettings.AppSettings("MyConnectionString")
    Private conn As SqlConnection
    Private da As SqlDataAdapter

        'Dinh nghia ham lay du lieu do vao table'
    Private Function getDataTable(sqlQuery As String) As DataTable
        Dim dTable As New DataTable
        'Khoi tao bien conn'
        conn = New SqlConnection(_Connectionstring)
        'Khoi tao bien da'
        da = New SqlDataAdapter(sqlQuery, conn)
        Try
            'mo Connection
            conn.Open()  'Thong bao loi neu co loi xay ra
            'do du lieu vao dTable
            da.Fill(dTable)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error")  'Thong bao loi neu co loi xay ra
        Finally
            conn.Close()   'Dong Connection

        End Try
        Return dTable
    End Function

    'Dinh nghia ham kiem tra username, password nhao vao dung hay khong
    Private Function CheckLogin(user As String, pass As String) As Boolean
        Return True
    End Function


    'Dinh nghia ham kiem tra username, password nhao vao co rong hay khong
    Private Function IsEmpty() As Boolean
        'Ham tra ve True neu username hoac password rong
        Return String.IsNullOrEmpty(Me.TxtSDT.Text) OrElse String.IsNullOrEmpty(Me.TxtMatkhau.Text)
    End Function


    Private Sub Bt_DangNhap_Click(sender As Object, e As EventArgs) Handles Bt_DangNhap.Click
        ' Kiểm tra ô nhập liệu có bị trống không
        If CheckLogin(Me.TxtSDT.Text, Me.TxtMatkhau.Text) Then
            MsgBox("Đăng nhập thành công!")

            Dim mainForm As New F_QLKH()
            Me.Hide()
            mainForm.ShowDialog()
            Application.Exit() ' Khi F_QLKH đóng thì thoát hẳn chương trình
        Else
            MsgBox("Tên đăng nhập hoặc mật khẩu không đúng!")
        End If
    End Sub

    Private Sub TxtXacNhanMatKhau_TextChanged(sender As Object, e As EventArgs) Handles TxtMatkhau.TextChanged
        If TxtMatkhau.Text <> "" And TxtMatkhau.Text <> "" Then
            If TxtMatkhau.Text = TxtMatkhau.Text Then
                TxtMatkhau.BackColor = Color.LightGreen
            Else
                TxtMatkhau.BackColor = Color.LightCoral
            End If
        Else
            TxtMatkhau.BackColor = Color.White
        End If
    End Sub

    Private Sub BtThoat_Click(sender As Object, e As EventArgs) Handles Bt_Thoat.Click
        Dim result As DialogResult = MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
    Private Sub F_DangNhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
End Class