<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCustomer
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
        grpCustomer = New GroupBox()
        tblMain = New TableLayoutPanel()
        tplLeftRow1 = New TableLayoutPanel()
        lblName = New Label()
        txtName = New TextBox()
        Label2 = New Label()
        tplRightRow1 = New TableLayoutPanel()
        lblPhone = New Label()
        txtPhone = New TextBox()
        Label3 = New Label()
        tplLeftRow2 = New TableLayoutPanel()
        lblAddress = New Label()
        txtAddress = New TextBox()
        Label4 = New Label()
        tplRightRow2 = New TableLayoutPanel()
        lblEmail = New Label()
        txtEmail = New TextBox()
        Label5 = New Label()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnRefresh = New Button()
        txtSearch = New TextBox()
        btnSearch = New Button()
        dgvCustomers = New DataGridView()
        Button1 = New Button()
        grpCustomer.SuspendLayout()
        tblMain.SuspendLayout()
        tplLeftRow1.SuspendLayout()
        tplRightRow1.SuspendLayout()
        tplLeftRow2.SuspendLayout()
        tplRightRow2.SuspendLayout()
        CType(dgvCustomers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' grpCustomer
        ' 
        grpCustomer.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        grpCustomer.BackColor = Color.FromArgb(CByte(245), CByte(249), CByte(253))
        grpCustomer.Controls.Add(tblMain)
        grpCustomer.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold)
        grpCustomer.ForeColor = Color.FromArgb(CByte(15), CByte(45), CByte(80))
        grpCustomer.Location = New Point(12, 12)
        grpCustomer.Name = "grpCustomer"
        grpCustomer.Size = New Size(776, 150)
        grpCustomer.TabIndex = 0
        grpCustomer.TabStop = False
        grpCustomer.Text = "Thông tin khách hàng"
        ' 
        ' tblMain
        ' 
        tblMain.BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        tblMain.ColumnCount = 2
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblMain.Controls.Add(tplLeftRow1, 0, 0)
        tblMain.Controls.Add(tplRightRow1, 1, 0)
        tblMain.Controls.Add(tplLeftRow2, 0, 1)
        tblMain.Controls.Add(tplRightRow2, 1, 1)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(3, 30)
        tblMain.Name = "tblMain"
        tblMain.Padding = New Padding(10)
        tblMain.RowCount = 2
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblMain.Size = New Size(770, 117)
        tblMain.TabIndex = 0
        ' 
        ' tplLeftRow1
        ' 
        tplLeftRow1.ColumnCount = 2
        tplLeftRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74.0F))
        tplLeftRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tplLeftRow1.Controls.Add(lblName, 0, 0)
        tplLeftRow1.Controls.Add(txtName, 1, 0)
        tplLeftRow1.Controls.Add(Label2, 1, 1)
        tplLeftRow1.Dock = DockStyle.Fill
        tplLeftRow1.Location = New Point(10, 10)
        tplLeftRow1.Margin = New Padding(0)
        tplLeftRow1.Name = "tplLeftRow1"
        tplLeftRow1.RowCount = 2
        tplLeftRow1.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tplLeftRow1.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        tplLeftRow1.Size = New Size(375, 48)
        tplLeftRow1.TabIndex = 0
        ' 
        ' lblName
        ' 
        lblName.Anchor = AnchorStyles.Left
        lblName.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblName.ForeColor = Color.White
        lblName.Location = New Point(3, 3)
        lblName.Name = "lblName"
        lblName.Size = New Size(68, 23)
        lblName.TabIndex = 0
        lblName.Text = "Tên khách hàng"
        ' 
        ' txtName
        ' 
        txtName.BorderStyle = BorderStyle.FixedSingle
        txtName.Dock = DockStyle.Fill
        txtName.Font = New Font("Segoe UI", 10.0F)
        txtName.Location = New Point(77, 3)
        txtName.Multiline = True
        txtName.Name = "txtName"
        txtName.Size = New Size(295, 24)
        txtName.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(245), CByte(249), CByte(253))
        Label2.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        Label2.ForeColor = Color.Red
        Label2.Location = New Point(77, 30)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 18)
        Label2.TabIndex = 2
        ' 
        ' tplRightRow1
        ' 
        tplRightRow1.ColumnCount = 2
        tplRightRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74.0F))
        tplRightRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tplRightRow1.Controls.Add(lblPhone, 0, 0)
        tplRightRow1.Controls.Add(txtPhone, 1, 0)
        tplRightRow1.Controls.Add(Label3, 1, 1)
        tplRightRow1.Dock = DockStyle.Fill
        tplRightRow1.Location = New Point(385, 10)
        tplRightRow1.Margin = New Padding(0)
        tplRightRow1.Name = "tplRightRow1"
        tplRightRow1.RowCount = 2
        tplRightRow1.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tplRightRow1.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        tplRightRow1.Size = New Size(375, 48)
        tplRightRow1.TabIndex = 1
        ' 
        ' lblPhone
        ' 
        lblPhone.Anchor = AnchorStyles.Left
        lblPhone.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblPhone.ForeColor = Color.White
        lblPhone.Location = New Point(3, 3)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(68, 23)
        lblPhone.TabIndex = 0
        lblPhone.Text = "Điện thoại"
        ' 
        ' txtPhone
        ' 
        txtPhone.BorderStyle = BorderStyle.FixedSingle
        txtPhone.Dock = DockStyle.Fill
        txtPhone.Font = New Font("Segoe UI", 10.0F)
        txtPhone.Location = New Point(77, 3)
        txtPhone.Multiline = True
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(295, 24)
        txtPhone.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        Label3.ForeColor = Color.Red
        Label3.Location = New Point(77, 30)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 18)
        Label3.TabIndex = 2
        ' 
        ' tplLeftRow2
        ' 
        tplLeftRow2.ColumnCount = 2
        tplLeftRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74.0F))
        tplLeftRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tplLeftRow2.Controls.Add(lblAddress, 0, 0)
        tplLeftRow2.Controls.Add(txtAddress, 1, 0)
        tplLeftRow2.Controls.Add(Label4, 1, 1)
        tplLeftRow2.Dock = DockStyle.Fill
        tplLeftRow2.Location = New Point(10, 58)
        tplLeftRow2.Margin = New Padding(0)
        tplLeftRow2.Name = "tplLeftRow2"
        tplLeftRow2.RowCount = 2
        tplLeftRow2.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tplLeftRow2.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        tplLeftRow2.Size = New Size(375, 49)
        tplLeftRow2.TabIndex = 2
        ' 
        ' lblAddress
        ' 
        lblAddress.Anchor = AnchorStyles.Left
        lblAddress.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAddress.ForeColor = Color.White
        lblAddress.Location = New Point(3, 4)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(68, 23)
        lblAddress.TabIndex = 0
        lblAddress.Text = "Địa chỉ"
        ' 
        ' txtAddress
        ' 
        txtAddress.BorderStyle = BorderStyle.FixedSingle
        txtAddress.Dock = DockStyle.Fill
        txtAddress.Font = New Font("Segoe UI", 10.0F)
        txtAddress.Location = New Point(77, 3)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(295, 25)
        txtAddress.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        Label4.ForeColor = Color.Red
        Label4.Location = New Point(77, 31)
        Label4.Name = "Label4"
        Label4.Size = New Size(0, 18)
        Label4.TabIndex = 2
        ' 
        ' tplRightRow2
        ' 
        tplRightRow2.ColumnCount = 2
        tplRightRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74.0F))
        tplRightRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tplRightRow2.Controls.Add(lblEmail, 0, 0)
        tplRightRow2.Controls.Add(txtEmail, 1, 0)
        tplRightRow2.Controls.Add(Label5, 1, 1)
        tplRightRow2.Dock = DockStyle.Fill
        tplRightRow2.Location = New Point(385, 58)
        tplRightRow2.Margin = New Padding(0)
        tplRightRow2.Name = "tplRightRow2"
        tplRightRow2.RowCount = 2
        tplRightRow2.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tplRightRow2.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        tplRightRow2.Size = New Size(375, 49)
        tplRightRow2.TabIndex = 3
        ' 
        ' lblEmail
        ' 
        lblEmail.Anchor = AnchorStyles.Left
        lblEmail.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblEmail.ForeColor = Color.White
        lblEmail.Location = New Point(3, 4)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(68, 23)
        lblEmail.TabIndex = 0
        lblEmail.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Dock = DockStyle.Fill
        txtEmail.Font = New Font("Segoe UI", 10.0F)
        txtEmail.Location = New Point(77, 3)
        txtEmail.Multiline = True
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(295, 25)
        txtEmail.TabIndex = 1
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        Label5.ForeColor = Color.Red
        Label5.Location = New Point(77, 31)
        Label5.Name = "Label5"
        Label5.Size = New Size(0, 18)
        Label5.TabIndex = 2
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnAdd.FlatAppearance.BorderSize = 0
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnAdd.ForeColor = Color.White
        btnAdd.Location = New Point(12, 170)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(95, 36)
        btnAdd.TabIndex = 1
        btnAdd.Text = "Thêm ➕"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnUpdate.FlatAppearance.BorderSize = 0
        btnUpdate.FlatStyle = FlatStyle.Flat
        btnUpdate.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(118, 170)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(105, 36)
        btnUpdate.TabIndex = 2
        btnUpdate.Text = "Cập nhật 🛠️"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnDelete.FlatAppearance.BorderSize = 0
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(234, 170)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(95, 36)
        btnDelete.TabIndex = 3
        btnDelete.Text = "Xóa 🚮"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(340, 170)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(95, 36)
        btnRefresh.TabIndex = 4
        btnRefresh.Text = "Làm mới ↻"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' txtSearch
        ' 
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Location = New Point(12, 212)
        txtSearch.Multiline = True
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(423, 30)
        txtSearch.TabIndex = 5
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnSearch.FlatAppearance.BorderSize = 0
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnSearch.ForeColor = Color.White
        btnSearch.Location = New Point(447, 212)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(102, 30)
        btnSearch.TabIndex = 6
        btnSearch.Text = "Tìm 🔍"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' dgvCustomers
        ' 
        dgvCustomers.AllowUserToAddRows = False
        DataGridViewCellStyle5.BackColor = Color.FromArgb(CByte(8), CByte(38), CByte(70))
        dgvCustomers.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        dgvCustomers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvCustomers.BackgroundColor = Color.FromArgb(CByte(8), CByte(25), CByte(45))
        dgvCustomers.BorderStyle = BorderStyle.None
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.FromArgb(CByte(3), CByte(30), CByte(60))
        DataGridViewCellStyle6.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        DataGridViewCellStyle6.ForeColor = Color.White
        DataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.True
        dgvCustomers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        dgvCustomers.ColumnHeadersHeight = 40
        DataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = SystemColors.Window
        DataGridViewCellStyle7.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle7.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(CByte(20), CByte(90), CByte(160))
        DataGridViewCellStyle7.SelectionForeColor = Color.White
        DataGridViewCellStyle7.WrapMode = DataGridViewTriState.False
        dgvCustomers.DefaultCellStyle = DataGridViewCellStyle7
        dgvCustomers.EnableHeadersVisualStyles = False
        dgvCustomers.GridColor = Color.FromArgb(CByte(20), CByte(60), CByte(100))
        dgvCustomers.Location = New Point(12, 246)
        dgvCustomers.MultiSelect = False
        dgvCustomers.Name = "dgvCustomers"
        dgvCustomers.RowHeadersVisible = False
        dgvCustomers.RowHeadersWidth = 51
        DataGridViewCellStyle8.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        DataGridViewCellStyle8.ForeColor = Color.White
        dgvCustomers.RowsDefaultCellStyle = DataGridViewCellStyle8
        dgvCustomers.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        dgvCustomers.RowTemplate.DefaultCellStyle.ForeColor = Color.White
        dgvCustomers.RowTemplate.Height = 36
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCustomers.Size = New Size(776, 192)
        dgvCustomers.TabIndex = 7
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(447, 170)
        Button1.Name = "Button1"
        Button1.Size = New Size(102, 36)
        Button1.TabIndex = 8
        Button1.Text = "Bỏ chọn ❌"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' frmCustomer
        ' 
        BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        ClientSize = New Size(800, 450)
        ControlBox = False
        Controls.Add(Button1)
        Controls.Add(dgvCustomers)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(btnRefresh)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(grpCustomer)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmCustomer"
        ShowIcon = False
        Text = "Quản lý khách hàng"
        grpCustomer.ResumeLayout(False)
        tblMain.ResumeLayout(False)
        tplLeftRow1.ResumeLayout(False)
        tplLeftRow1.PerformLayout()
        tplRightRow1.ResumeLayout(False)
        tplRightRow1.PerformLayout()
        tplLeftRow2.ResumeLayout(False)
        tplLeftRow2.PerformLayout()
        tplRightRow2.ResumeLayout(False)
        tplRightRow2.PerformLayout()
        CType(dgvCustomers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents grpCustomer As GroupBox
    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tplLeftRow1 As TableLayoutPanel
    Friend WithEvents tplRightRow1 As TableLayoutPanel
    Friend WithEvents tplLeftRow2 As TableLayoutPanel
    Friend WithEvents tplRightRow2 As TableLayoutPanel
    Friend WithEvents lblName As Label
    Friend WithEvents lblPhone As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvCustomers As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label

End Class
