<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmProduct
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        grpProduct = New GroupBox()
        tblMain = New TableLayoutPanel()
        tplLeftRow1 = New TableLayoutPanel()
        lblMa = New Label()
        txtMaHang = New TextBox()
        tplRightRow1 = New TableLayoutPanel()
        lblTen = New Label()
        txtTenHang = New TextBox()
        tplLeftRow2 = New TableLayoutPanel()
        lblNhom = New Label()
        cboNhomHang = New ComboBox()
        tplRightRow2 = New TableLayoutPanel()
        lblDonVi = New Label()
        cboDonVi = New ComboBox()
        btnThem = New Button()
        btnCapNhat = New Button()
        btnXoa = New Button()
        btnLamMoi = New Button()
        btnClearSelection = New Button()
        txtSearch = New TextBox()
        btnSearch = New Button()
        dgvProduct = New DataGridView()
        txtCategoryName = New TextBox()
        txtCategoryDesc = New TextBox()
        btnAddCategory = New Button()
        Label1 = New Label()
        Label2 = New Label()
        grpProduct.SuspendLayout()
        tblMain.SuspendLayout()
        tplLeftRow1.SuspendLayout()
        tplRightRow1.SuspendLayout()
        tplLeftRow2.SuspendLayout()
        tplRightRow2.SuspendLayout()
        CType(dgvProduct, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' grpProduct
        ' 
        grpProduct.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        grpProduct.BackColor = Color.FromArgb(CByte(245), CByte(249), CByte(253))
        grpProduct.Controls.Add(tblMain)
        grpProduct.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        grpProduct.ForeColor = Color.FromArgb(CByte(30), CByte(70), CByte(120))
        grpProduct.Location = New Point(12, 12)
        grpProduct.Name = "grpProduct"
        grpProduct.Size = New Size(776, 150)
        grpProduct.TabIndex = 0
        grpProduct.TabStop = False
        grpProduct.Text = "Thông tin hàng hóa"
        ' 
        ' tblMain
        ' 
        tblMain.BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        tblMain.ColumnCount = 2
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tblMain.Controls.Add(tplLeftRow1, 0, 0)
        tblMain.Controls.Add(tplRightRow1, 1, 0)
        tblMain.Controls.Add(tplLeftRow2, 0, 1)
        tblMain.Controls.Add(tplRightRow2, 1, 1)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(3, 25)
        tblMain.Name = "tblMain"
        tblMain.Padding = New Padding(10)
        tblMain.RowCount = 2
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        tblMain.Size = New Size(770, 122)
        tblMain.TabIndex = 0
        ' 
        ' tplLeftRow1
        ' 
        tplLeftRow1.ColumnCount = 2
        tplLeftRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplLeftRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplLeftRow1.Controls.Add(lblMa, 0, 0)
        tplLeftRow1.Controls.Add(txtMaHang, 1, 0)
        tplLeftRow1.Dock = DockStyle.Fill
        tplLeftRow1.Location = New Point(10, 10)
        tplLeftRow1.Margin = New Padding(0)
        tplLeftRow1.Name = "tplLeftRow1"
        tplLeftRow1.RowCount = 2
        tplLeftRow1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplLeftRow1.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplLeftRow1.Size = New Size(375, 51)
        tplLeftRow1.TabIndex = 0
        ' 
        ' lblMa
        ' 
        lblMa.Anchor = AnchorStyles.Left
        lblMa.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblMa.ForeColor = Color.White
        lblMa.Location = New Point(3, 5)
        lblMa.Name = "lblMa"
        lblMa.Size = New Size(68, 23)
        lblMa.TabIndex = 0
        lblMa.Text = "Mã hàng"
        ' 
        ' txtMaHang
        ' 
        txtMaHang.BorderStyle = BorderStyle.FixedSingle
        txtMaHang.Dock = DockStyle.Fill
        txtMaHang.Font = New Font("Segoe UI", 10F)
        txtMaHang.Location = New Point(77, 3)
        txtMaHang.Multiline = True
        txtMaHang.Name = "txtMaHang"
        txtMaHang.Size = New Size(295, 27)
        txtMaHang.TabIndex = 1
        ' 
        ' tplRightRow1
        ' 
        tplRightRow1.ColumnCount = 2
        tplRightRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplRightRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplRightRow1.Controls.Add(lblTen, 0, 0)
        tplRightRow1.Controls.Add(txtTenHang, 1, 0)
        tplRightRow1.Dock = DockStyle.Fill
        tplRightRow1.Location = New Point(385, 10)
        tplRightRow1.Margin = New Padding(0)
        tplRightRow1.Name = "tplRightRow1"
        tplRightRow1.RowCount = 2
        tplRightRow1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplRightRow1.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplRightRow1.Size = New Size(375, 51)
        tplRightRow1.TabIndex = 1
        ' 
        ' lblTen
        ' 
        lblTen.Anchor = AnchorStyles.Left
        lblTen.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTen.ForeColor = Color.White
        lblTen.Location = New Point(3, 5)
        lblTen.Name = "lblTen"
        lblTen.Size = New Size(68, 23)
        lblTen.TabIndex = 0
        lblTen.Text = "Tên hàng"
        ' 
        ' txtTenHang
        ' 
        txtTenHang.BorderStyle = BorderStyle.FixedSingle
        txtTenHang.Dock = DockStyle.Fill
        txtTenHang.Font = New Font("Segoe UI", 10F)
        txtTenHang.Location = New Point(77, 3)
        txtTenHang.Multiline = True
        txtTenHang.Name = "txtTenHang"
        txtTenHang.Size = New Size(295, 27)
        txtTenHang.TabIndex = 1
        ' 
        ' tplLeftRow2
        ' 
        tplLeftRow2.ColumnCount = 2
        tplLeftRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplLeftRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplLeftRow2.Controls.Add(lblNhom, 0, 0)
        tplLeftRow2.Controls.Add(cboNhomHang, 1, 0)
        tplLeftRow2.Dock = DockStyle.Fill
        tplLeftRow2.Location = New Point(10, 61)
        tplLeftRow2.Margin = New Padding(0)
        tplLeftRow2.Name = "tplLeftRow2"
        tplLeftRow2.RowCount = 2
        tplLeftRow2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplLeftRow2.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplLeftRow2.Size = New Size(375, 51)
        tplLeftRow2.TabIndex = 2
        ' 
        ' lblNhom
        ' 
        lblNhom.Anchor = AnchorStyles.Left
        lblNhom.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblNhom.ForeColor = Color.White
        lblNhom.Location = New Point(3, 5)
        lblNhom.Name = "lblNhom"
        lblNhom.Size = New Size(68, 23)
        lblNhom.TabIndex = 0
        lblNhom.Text = "Nhóm hàng"
        ' 
        ' cboNhomHang
        ' 
        cboNhomHang.BackColor = Color.White
        cboNhomHang.Dock = DockStyle.Fill
        cboNhomHang.DropDownStyle = ComboBoxStyle.DropDownList
        cboNhomHang.FlatStyle = FlatStyle.Flat
        cboNhomHang.Font = New Font("Segoe UI", 10F)
        cboNhomHang.ForeColor = Color.Black
        cboNhomHang.Location = New Point(77, 3)
        cboNhomHang.Name = "cboNhomHang"
        cboNhomHang.Size = New Size(295, 25)
        cboNhomHang.TabIndex = 1
        ' 
        ' tplRightRow2
        ' 
        tplRightRow2.ColumnCount = 2
        tplRightRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplRightRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplRightRow2.Controls.Add(lblDonVi, 0, 0)
        tplRightRow2.Controls.Add(cboDonVi, 1, 0)
        tplRightRow2.Dock = DockStyle.Fill
        tplRightRow2.Location = New Point(385, 61)
        tplRightRow2.Margin = New Padding(0)
        tplRightRow2.Name = "tplRightRow2"
        tplRightRow2.RowCount = 2
        tplRightRow2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplRightRow2.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplRightRow2.Size = New Size(375, 51)
        tplRightRow2.TabIndex = 3
        ' 
        ' lblDonVi
        ' 
        lblDonVi.Anchor = AnchorStyles.Left
        lblDonVi.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblDonVi.ForeColor = Color.White
        lblDonVi.Location = New Point(3, 5)
        lblDonVi.Name = "lblDonVi"
        lblDonVi.Size = New Size(68, 23)
        lblDonVi.TabIndex = 0
        lblDonVi.Text = "Đơn vị"
        ' 
        ' cboDonVi
        ' 
        cboDonVi.BackColor = Color.White
        cboDonVi.Dock = DockStyle.Fill
        cboDonVi.FlatStyle = FlatStyle.Flat
        cboDonVi.Font = New Font("Segoe UI", 10F)
        cboDonVi.ForeColor = Color.Black
        cboDonVi.Location = New Point(77, 3)
        cboDonVi.Name = "cboDonVi"
        cboDonVi.Size = New Size(295, 25)
        cboDonVi.TabIndex = 1
        ' 
        ' btnThem
        ' 
        btnThem.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnThem.FlatAppearance.BorderSize = 0
        btnThem.FlatStyle = FlatStyle.Flat
        btnThem.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnThem.ForeColor = Color.White
        btnThem.Location = New Point(12, 170)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(95, 36)
        btnThem.TabIndex = 1
        btnThem.Text = "Thêm ➕"
        btnThem.UseVisualStyleBackColor = False
        ' 
        ' btnCapNhat
        ' 
        btnCapNhat.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnCapNhat.FlatAppearance.BorderSize = 0
        btnCapNhat.FlatStyle = FlatStyle.Flat
        btnCapNhat.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnCapNhat.ForeColor = Color.White
        btnCapNhat.Location = New Point(118, 170)
        btnCapNhat.Name = "btnCapNhat"
        btnCapNhat.Size = New Size(105, 36)
        btnCapNhat.TabIndex = 2
        btnCapNhat.Text = "Cập nhật 🛠️"
        btnCapNhat.UseVisualStyleBackColor = False
        ' 
        ' btnXoa
        ' 
        btnXoa.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnXoa.FlatAppearance.BorderSize = 0
        btnXoa.FlatStyle = FlatStyle.Flat
        btnXoa.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnXoa.ForeColor = Color.White
        btnXoa.Location = New Point(234, 170)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(95, 36)
        btnXoa.TabIndex = 3
        btnXoa.Text = "Xóa 🚮"
        btnXoa.UseVisualStyleBackColor = False
        ' 
        ' btnLamMoi
        ' 
        btnLamMoi.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnLamMoi.FlatAppearance.BorderSize = 0
        btnLamMoi.FlatStyle = FlatStyle.Flat
        btnLamMoi.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnLamMoi.ForeColor = Color.White
        btnLamMoi.Location = New Point(340, 170)
        btnLamMoi.Name = "btnLamMoi"
        btnLamMoi.Size = New Size(95, 36)
        btnLamMoi.TabIndex = 4
        btnLamMoi.Text = "Làm mới ↻"
        btnLamMoi.UseVisualStyleBackColor = False
        ' 
        ' btnClearSelection
        ' 
        btnClearSelection.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnClearSelection.FlatAppearance.BorderSize = 0
        btnClearSelection.FlatStyle = FlatStyle.Flat
        btnClearSelection.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnClearSelection.ForeColor = Color.White
        btnClearSelection.Location = New Point(450, 213)
        btnClearSelection.Name = "btnClearSelection"
        btnClearSelection.Size = New Size(82, 27)
        btnClearSelection.TabIndex = 5
        btnClearSelection.Text = "Bỏ chọn"
        btnClearSelection.UseVisualStyleBackColor = False
        ' 
        ' txtSearch
        ' 
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Font = New Font("Segoe UI", 9F)
        txtSearch.Location = New Point(12, 212)
        txtSearch.Multiline = True
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(339, 30)
        txtSearch.TabIndex = 5
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnSearch.FlatAppearance.BorderSize = 0
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnSearch.ForeColor = Color.White
        btnSearch.Location = New Point(357, 212)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(78, 30)
        btnSearch.TabIndex = 6
        btnSearch.Text = "Tìm 🔍"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' dgvProduct
        ' 
        dgvProduct.AllowUserToAddRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(8), CByte(38), CByte(70))
        dgvProduct.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvProduct.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvProduct.BackgroundColor = Color.FromArgb(CByte(8), CByte(25), CByte(45))
        dgvProduct.BorderStyle = BorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(3), CByte(30), CByte(60))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvProduct.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvProduct.ColumnHeadersHeight = 40
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Window
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(20), CByte(90), CByte(160))
        DataGridViewCellStyle3.SelectionForeColor = Color.White
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvProduct.DefaultCellStyle = DataGridViewCellStyle3
        dgvProduct.EnableHeadersVisualStyles = False
        dgvProduct.GridColor = Color.FromArgb(CByte(20), CByte(60), CByte(100))
        dgvProduct.Location = New Point(12, 246)
        dgvProduct.MultiSelect = False
        dgvProduct.Name = "dgvProduct"
        dgvProduct.RowHeadersVisible = False
        dgvProduct.RowHeadersWidth = 51
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        DataGridViewCellStyle4.ForeColor = Color.White
        dgvProduct.RowsDefaultCellStyle = DataGridViewCellStyle4
        dgvProduct.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        dgvProduct.RowTemplate.DefaultCellStyle.ForeColor = Color.White
        dgvProduct.RowTemplate.Height = 36
        dgvProduct.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProduct.Size = New Size(776, 192)
        dgvProduct.TabIndex = 7
        ' 
        ' txtCategoryName
        ' 
        txtCategoryName.BorderStyle = BorderStyle.FixedSingle
        txtCategoryName.Font = New Font("Segoe UI", 9F)
        txtCategoryName.Location = New Point(450, 184)
        txtCategoryName.Multiline = True
        txtCategoryName.Name = "txtCategoryName"
        txtCategoryName.Size = New Size(157, 23)
        txtCategoryName.TabIndex = 9
        ' 
        ' txtCategoryDesc
        ' 
        txtCategoryDesc.BorderStyle = BorderStyle.FixedSingle
        txtCategoryDesc.Font = New Font("Segoe UI", 8F)
        txtCategoryDesc.Location = New Point(618, 184)
        txtCategoryDesc.Multiline = True
        txtCategoryDesc.Name = "txtCategoryDesc"
        txtCategoryDesc.Size = New Size(167, 56)
        txtCategoryDesc.TabIndex = 11
        ' 
        ' btnAddCategory
        ' 
        btnAddCategory.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnAddCategory.FlatAppearance.BorderSize = 0
        btnAddCategory.FlatStyle = FlatStyle.Flat
        btnAddCategory.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnAddCategory.ForeColor = Color.White
        btnAddCategory.Location = New Point(538, 213)
        btnAddCategory.Name = "btnAddCategory"
        btnAddCategory.Size = New Size(69, 27)
        btnAddCategory.TabIndex = 12
        btnAddCategory.Text = "Thêm nhóm"
        btnAddCategory.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        Label1.Font = New Font("Segoe UI", 8F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(450, 169)
        Label1.Name = "Label1"
        Label1.Size = New Size(70, 13)
        Label1.TabIndex = 13
        Label1.Text = "Nhóm hàng"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 8F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(618, 169)
        Label2.Name = "Label2"
        Label2.Size = New Size(38, 13)
        Label2.TabIndex = 14
        Label2.Text = "Mô tả"
        ' 
        ' frmProduct
        ' 
        BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        ClientSize = New Size(800, 450)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(grpProduct)
        Controls.Add(btnThem)
        Controls.Add(btnCapNhat)
        Controls.Add(btnXoa)
        Controls.Add(btnLamMoi)
        Controls.Add(txtCategoryName)
        Controls.Add(txtCategoryDesc)
        Controls.Add(btnAddCategory)
        Controls.Add(txtSearch)
        Controls.Add(btnSearch)
        Controls.Add(dgvProduct)
        Controls.Add(btnClearSelection)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        Name = "frmProduct"
        Text = "Quản lý hàng hóa"
        grpProduct.ResumeLayout(False)
        tblMain.ResumeLayout(False)
        tplLeftRow1.ResumeLayout(False)
        tplLeftRow1.PerformLayout()
        tplRightRow1.ResumeLayout(False)
        tplRightRow1.PerformLayout()
        tplLeftRow2.ResumeLayout(False)
        tplRightRow2.ResumeLayout(False)
        CType(dgvProduct, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub


    Friend WithEvents grpProduct As GroupBox
    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tplLeftRow1 As TableLayoutPanel
    Friend WithEvents tplRightRow1 As TableLayoutPanel
    Friend WithEvents tplLeftRow2 As TableLayoutPanel
    Friend WithEvents tplRightRow2 As TableLayoutPanel
    Friend WithEvents txtMaHang As TextBox
    Friend WithEvents txtTenHang As TextBox
    Friend WithEvents cboNhomHang As ComboBox
    Friend WithEvents cboDonVi As ComboBox

    Friend WithEvents btnThem As Button
    Friend WithEvents btnCapNhat As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnLamMoi As Button

    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button

    Friend WithEvents dgvProduct As DataGridView
    Friend WithEvents lblMa As Label
    Friend WithEvents lblTen As Label
    Friend WithEvents lblNhom As Label
    Friend WithEvents lblDonVi As Label
    Friend WithEvents txtCategoryName As TextBox
    Friend WithEvents txtCategoryDesc As TextBox
    Friend WithEvents btnAddCategory As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnClearSelection As Button

End Class