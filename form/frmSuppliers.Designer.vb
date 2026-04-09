<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSuppliers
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        grpSupplier = New GroupBox()
        tblMain = New TableLayoutPanel()
        tplLeftRow1 = New TableLayoutPanel()
        lblName = New Label()
        txtName = New TextBox()
        tplRightRow1 = New TableLayoutPanel()
        lblPhone = New Label()
        txtPhone = New TextBox()
        tplLeftRow2 = New TableLayoutPanel()
        lblAddress = New Label()
        txtAddress = New TextBox()
        tplRightRow2 = New TableLayoutPanel()
        lblEmail = New Label()
        txtEmail = New TextBox()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnRefresh = New Button()
        btnClearSelection = New Button()
        txtSearch = New TextBox()
        btnSearch = New Button()
        dgvSuppliers = New DataGridView()
        grpSupplier.SuspendLayout()
        tblMain.SuspendLayout()
        tplLeftRow1.SuspendLayout()
        tplRightRow1.SuspendLayout()
        tplLeftRow2.SuspendLayout()
        tplRightRow2.SuspendLayout()
        CType(dgvSuppliers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' grpSupplier
        ' 
        grpSupplier.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        grpSupplier.BackColor = Color.FromArgb(CByte(245), CByte(249), CByte(253))
        grpSupplier.Controls.Add(tblMain)
        grpSupplier.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        grpSupplier.ForeColor = Color.FromArgb(CByte(15), CByte(45), CByte(80))
        grpSupplier.Location = New Point(12, 12)
        grpSupplier.Name = "grpSupplier"
        grpSupplier.Size = New Size(801, 150)
        grpSupplier.TabIndex = 0
        grpSupplier.TabStop = False
        grpSupplier.Text = "Thông tin nhà cung cấp"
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
        tblMain.Size = New Size(795, 122)
        tblMain.TabIndex = 0
        ' 
        ' tplLeftRow1
        ' 
        tplLeftRow1.ColumnCount = 2
        tplLeftRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplLeftRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplLeftRow1.Controls.Add(lblName, 0, 0)
        tplLeftRow1.Controls.Add(txtName, 1, 0)
        tplLeftRow1.Dock = DockStyle.Fill
        tplLeftRow1.Location = New Point(10, 10)
        tplLeftRow1.Margin = New Padding(0)
        tplLeftRow1.Name = "tplLeftRow1"
        tplLeftRow1.RowCount = 2
        tplLeftRow1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplLeftRow1.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplLeftRow1.Size = New Size(387, 51)
        tplLeftRow1.TabIndex = 0
        ' 
        ' lblName
        ' 
        lblName.Anchor = AnchorStyles.Left
        lblName.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblName.ForeColor = Color.White
        lblName.Location = New Point(3, 5)
        lblName.Name = "lblName"
        lblName.Size = New Size(68, 23)
        lblName.TabIndex = 0
        lblName.Text = "Tên nhà cung cấp"
        ' 
        ' txtName
        ' 
        txtName.BorderStyle = BorderStyle.FixedSingle
        txtName.Dock = DockStyle.Fill
        txtName.Font = New Font("Segoe UI", 10F)
        txtName.Location = New Point(77, 3)
        txtName.Multiline = True
        txtName.Name = "txtName"
        txtName.Size = New Size(307, 27)
        txtName.TabIndex = 1
        ' 
        ' tplRightRow1
        ' 
        tplRightRow1.ColumnCount = 2
        tplRightRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplRightRow1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplRightRow1.Controls.Add(lblPhone, 0, 0)
        tplRightRow1.Controls.Add(txtPhone, 1, 0)
        tplRightRow1.Dock = DockStyle.Fill
        tplRightRow1.Location = New Point(397, 10)
        tplRightRow1.Margin = New Padding(0)
        tplRightRow1.Name = "tplRightRow1"
        tplRightRow1.RowCount = 2
        tplRightRow1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplRightRow1.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplRightRow1.Size = New Size(388, 51)
        tplRightRow1.TabIndex = 1
        ' 
        ' lblPhone
        ' 
        lblPhone.Anchor = AnchorStyles.Left
        lblPhone.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblPhone.ForeColor = Color.White
        lblPhone.Location = New Point(3, 5)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(68, 23)
        lblPhone.TabIndex = 0
        lblPhone.Text = "Điện thoại"
        ' 
        ' txtPhone
        ' 
        txtPhone.BorderStyle = BorderStyle.FixedSingle
        txtPhone.Dock = DockStyle.Fill
        txtPhone.Font = New Font("Segoe UI", 10F)
        txtPhone.Location = New Point(77, 3)
        txtPhone.Multiline = True
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(308, 27)
        txtPhone.TabIndex = 1
        ' 
        ' tplLeftRow2
        ' 
        tplLeftRow2.ColumnCount = 2
        tplLeftRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplLeftRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplLeftRow2.Controls.Add(lblAddress, 0, 0)
        tplLeftRow2.Controls.Add(txtAddress, 1, 0)
        tplLeftRow2.Dock = DockStyle.Fill
        tplLeftRow2.Location = New Point(10, 61)
        tplLeftRow2.Margin = New Padding(0)
        tplLeftRow2.Name = "tplLeftRow2"
        tplLeftRow2.RowCount = 2
        tplLeftRow2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplLeftRow2.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplLeftRow2.Size = New Size(387, 51)
        tplLeftRow2.TabIndex = 2
        ' 
        ' lblAddress
        ' 
        lblAddress.Anchor = AnchorStyles.Left
        lblAddress.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblAddress.ForeColor = Color.White
        lblAddress.Location = New Point(3, 5)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(68, 23)
        lblAddress.TabIndex = 0
        lblAddress.Text = "Địa chỉ"
        ' 
        ' txtAddress
        ' 
        txtAddress.BorderStyle = BorderStyle.FixedSingle
        txtAddress.Dock = DockStyle.Fill
        txtAddress.Font = New Font("Segoe UI", 10F)
        txtAddress.Location = New Point(77, 3)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(307, 27)
        txtAddress.TabIndex = 1
        ' 
        ' tplRightRow2
        ' 
        tplRightRow2.ColumnCount = 2
        tplRightRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 74F))
        tplRightRow2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tplRightRow2.Controls.Add(lblEmail, 0, 0)
        tplRightRow2.Controls.Add(txtEmail, 1, 0)
        tplRightRow2.Dock = DockStyle.Fill
        tplRightRow2.Location = New Point(397, 61)
        tplRightRow2.Margin = New Padding(0)
        tplRightRow2.Name = "tplRightRow2"
        tplRightRow2.RowCount = 2
        tplRightRow2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tplRightRow2.RowStyles.Add(New RowStyle(SizeType.Absolute, 18F))
        tplRightRow2.Size = New Size(388, 51)
        tplRightRow2.TabIndex = 3
        ' 
        ' lblEmail
        ' 
        lblEmail.Anchor = AnchorStyles.Left
        lblEmail.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblEmail.ForeColor = Color.White
        lblEmail.Location = New Point(3, 5)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(68, 23)
        lblEmail.TabIndex = 0
        lblEmail.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Dock = DockStyle.Fill
        txtEmail.Font = New Font("Segoe UI", 10F)
        txtEmail.Location = New Point(77, 3)
        txtEmail.Multiline = True
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(308, 27)
        txtEmail.TabIndex = 1
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnAdd.FlatAppearance.BorderSize = 0
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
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
        btnUpdate.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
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
        btnDelete.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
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
        btnRefresh.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(340, 170)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(95, 36)
        btnRefresh.TabIndex = 4
        btnRefresh.Text = "Làm mới ↻"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnClearSelection
        ' 
        btnClearSelection.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnClearSelection.FlatAppearance.BorderSize = 0
        btnClearSelection.FlatStyle = FlatStyle.Flat
        btnClearSelection.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnClearSelection.ForeColor = Color.White
        btnClearSelection.Location = New Point(447, 170)
        btnClearSelection.Name = "btnClearSelection"
        btnClearSelection.Size = New Size(102, 36)
        btnClearSelection.TabIndex = 8
        btnClearSelection.Text = "Bỏ chọn ❌"
        btnClearSelection.UseVisualStyleBackColor = False
        ' 
        ' txtSearch
        ' 
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Font = New Font("Segoe UI", 9F)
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
        btnSearch.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnSearch.ForeColor = Color.White
        btnSearch.Location = New Point(447, 212)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(102, 30)
        btnSearch.TabIndex = 6
        btnSearch.Text = "Tìm 🔍"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' dgvSuppliers
        ' 
        dgvSuppliers.AllowUserToAddRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(8), CByte(38), CByte(70))
        dgvSuppliers.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvSuppliers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvSuppliers.BackgroundColor = Color.FromArgb(CByte(8), CByte(25), CByte(45))
        dgvSuppliers.BorderStyle = BorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(3), CByte(30), CByte(60))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvSuppliers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvSuppliers.ColumnHeadersHeight = 40
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Window
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(20), CByte(90), CByte(160))
        DataGridViewCellStyle3.SelectionForeColor = Color.White
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvSuppliers.DefaultCellStyle = DataGridViewCellStyle3
        dgvSuppliers.EnableHeadersVisualStyles = False
        dgvSuppliers.GridColor = Color.FromArgb(CByte(20), CByte(60), CByte(100))
        dgvSuppliers.Location = New Point(12, 246)
        dgvSuppliers.MultiSelect = False
        dgvSuppliers.Name = "dgvSuppliers"
        dgvSuppliers.RowHeadersVisible = False
        dgvSuppliers.RowHeadersWidth = 51
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        DataGridViewCellStyle4.ForeColor = Color.White
        dgvSuppliers.RowsDefaultCellStyle = DataGridViewCellStyle4
        dgvSuppliers.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        dgvSuppliers.RowTemplate.DefaultCellStyle.ForeColor = Color.White
        dgvSuppliers.RowTemplate.Height = 36
        dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSuppliers.Size = New Size(801, 192)
        dgvSuppliers.TabIndex = 7
        ' 
        ' frmSuppliers
        ' 
        BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        ClientSize = New Size(825, 450)
        Controls.Add(dgvSuppliers)
        Controls.Add(btnClearSelection)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(btnRefresh)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(grpSupplier)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        Name = "frmSuppliers"
        Text = "Quản lý nhà cung cấp"
        grpSupplier.ResumeLayout(False)
        tblMain.ResumeLayout(False)
        tplLeftRow1.ResumeLayout(False)
        tplLeftRow1.PerformLayout()
        tplRightRow1.ResumeLayout(False)
        tplRightRow1.PerformLayout()
        tplLeftRow2.ResumeLayout(False)
        tplLeftRow2.PerformLayout()
        tplRightRow2.ResumeLayout(False)
        tplRightRow2.PerformLayout()
        CType(dgvSuppliers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents grpSupplier As GroupBox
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
    Friend WithEvents dgvSuppliers As DataGridView
    Friend WithEvents btnClearSelection As Button

End Class
