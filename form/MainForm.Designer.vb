<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits Form

    Friend WithEvents menuStrip1 As MenuStrip
    Friend WithEvents menuDanhMuc As ToolStripMenuItem
    Friend WithEvents menuHangHoa As ToolStripMenuItem
    Friend WithEvents menuNhaCungCap As ToolStripMenuItem
    Friend WithEvents menuKhachHang As ToolStripMenuItem

    Friend WithEvents menuKho As ToolStripMenuItem
    Friend WithEvents menuNhapKho As ToolStripMenuItem
    Friend WithEvents menuXuatKho As ToolStripMenuItem
    Friend WithEvents menuTonKho As ToolStripMenuItem

    Friend WithEvents menuBaoCao As ToolStripMenuItem

    ' Header buttons
    Friend WithEvents headerPanel As FlowLayoutPanel
    Friend WithEvents btnProducts As Button
    Friend WithEvents btnSuppliers As Button
    Friend WithEvents btnCustomers As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnImport As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents btnStatistics As Button
    Friend WithEvents BtnLogout As Button


    ' Content panel to host child forms
    Friend WithEvents contentPanel As Panel

    Private Sub InitializeComponent()
        menuStrip1 = New MenuStrip()
        menuDanhMuc = New ToolStripMenuItem()
        menuHangHoa = New ToolStripMenuItem()
        menuNhaCungCap = New ToolStripMenuItem()
        menuKhachHang = New ToolStripMenuItem()
        menuKho = New ToolStripMenuItem()
        menuNhapKho = New ToolStripMenuItem()
        menuXuatKho = New ToolStripMenuItem()
        menuTonKho = New ToolStripMenuItem()
        menuBaoCao = New ToolStripMenuItem()
        headerPanel = New FlowLayoutPanel()
        btnProducts = New Button()
        btnSuppliers = New Button()
        btnCustomers = New Button()
        btnInventory = New Button()
        btnImport = New Button()
        btnExport = New Button()
        btnStatistics = New Button()
        BtnLogout = New Button()
        contentPanel = New Panel()
        menuStrip1.SuspendLayout()
        headerPanel.SuspendLayout()
        SuspendLayout()
        ' 
        ' menuStrip1
        ' 
        menuStrip1.AutoSize = False
        menuStrip1.ImageScalingSize = New Size(20, 20)
        menuStrip1.Items.AddRange(New ToolStripItem() {menuDanhMuc, menuKho, menuBaoCao})
        menuStrip1.Location = New Point(0, 0)
        menuStrip1.Name = "menuStrip1"
        menuStrip1.Size = New Size(691, 60)
        menuStrip1.TabIndex = 0
        menuStrip1.Visible = False
        ' 
        ' menuDanhMuc
        ' 
        menuDanhMuc.DropDownItems.AddRange(New ToolStripItem() {menuHangHoa, menuNhaCungCap, menuKhachHang})
        menuDanhMuc.Name = "menuDanhMuc"
        menuDanhMuc.Size = New Size(74, 56)
        menuDanhMuc.Text = "Danh mục"
        ' 
        ' menuHangHoa
        ' 
        menuHangHoa.Name = "menuHangHoa"
        menuHangHoa.Size = New Size(148, 22)
        menuHangHoa.Text = "Hàng hóa"
        ' 
        ' menuNhaCungCap
        ' 
        menuNhaCungCap.Name = "menuNhaCungCap"
        menuNhaCungCap.Size = New Size(148, 22)
        menuNhaCungCap.Text = "Nhà cung cấp"
        ' 
        ' menuKhachHang
        ' 
        menuKhachHang.Name = "menuKhachHang"
        menuKhachHang.Size = New Size(148, 22)
        menuKhachHang.Text = "Khách hàng"
        ' 
        ' menuKho
        ' 
        menuKho.DropDownItems.AddRange(New ToolStripItem() {menuNhapKho, menuXuatKho, menuTonKho})
        menuKho.Name = "menuKho"
        menuKho.Size = New Size(40, 56)
        menuKho.Text = "Kho"
        ' 
        ' menuNhapKho
        ' 
        menuNhapKho.Name = "menuNhapKho"
        menuNhapKho.Size = New Size(126, 22)
        menuNhapKho.Text = "Nhập kho"
        ' 
        ' menuXuatKho
        ' 
        menuXuatKho.Name = "menuXuatKho"
        menuXuatKho.Size = New Size(126, 22)
        menuXuatKho.Text = "Xuất kho"
        ' 
        ' menuTonKho
        ' 
        menuTonKho.Name = "menuTonKho"
        menuTonKho.Size = New Size(126, 22)
        menuTonKho.Text = "Tồn kho"
        ' 
        ' menuBaoCao
        ' 
        menuBaoCao.Name = "menuBaoCao"
        menuBaoCao.Size = New Size(61, 56)
        menuBaoCao.Text = "Báo cáo"
        ' 
        ' headerPanel
        ' 
        headerPanel.BackColor = Color.FromArgb(CByte(8), CByte(25), CByte(45))
        headerPanel.Controls.Add(btnProducts)
        headerPanel.Controls.Add(btnSuppliers)
        headerPanel.Controls.Add(btnCustomers)
        headerPanel.Controls.Add(btnInventory)
        headerPanel.Controls.Add(btnImport)
        headerPanel.Controls.Add(btnExport)
        headerPanel.Controls.Add(btnStatistics)
        headerPanel.Controls.Add(BtnLogout)
        headerPanel.Dock = DockStyle.Top
        headerPanel.Location = New Point(0, 0)
        headerPanel.Name = "headerPanel"
        headerPanel.Padding = New Padding(10)
        headerPanel.Size = New Size(1111, 70)
        headerPanel.TabIndex = 1
        headerPanel.WrapContents = False
        ' 
        ' btnProducts
        ' 
        btnProducts.FlatStyle = FlatStyle.Flat
        btnProducts.Font = New Font("Segoe UI", 9.0F)
        btnProducts.Location = New Point(16, 16)
        btnProducts.Margin = New Padding(6)
        btnProducts.Name = "btnProducts"
        btnProducts.Size = New Size(110, 40)
        btnProducts.TabIndex = 0
        btnProducts.Text = "Hàng hóa 📦"
        ' 
        ' btnSuppliers
        ' 
        btnSuppliers.FlatStyle = FlatStyle.Flat
        btnSuppliers.Font = New Font("Segoe UI", 9.0F)
        btnSuppliers.Location = New Point(138, 16)
        btnSuppliers.Margin = New Padding(6)
        btnSuppliers.Name = "btnSuppliers"
        btnSuppliers.Size = New Size(138, 40)
        btnSuppliers.TabIndex = 1
        btnSuppliers.Text = "Nhà cung cấp " & ChrW(55358) & ChrW(56605)
        ' 
        ' btnCustomers
        ' 
        btnCustomers.FlatStyle = FlatStyle.Flat
        btnCustomers.Font = New Font("Segoe UI", 9.0F)
        btnCustomers.Location = New Point(288, 16)
        btnCustomers.Margin = New Padding(6)
        btnCustomers.Name = "btnCustomers"
        btnCustomers.Size = New Size(122, 40)
        btnCustomers.TabIndex = 2
        btnCustomers.Text = "Khách hàng 👥"
        ' 
        ' btnInventory
        ' 
        btnInventory.FlatStyle = FlatStyle.Flat
        btnInventory.Font = New Font("Segoe UI", 9.0F)
        btnInventory.Location = New Point(422, 16)
        btnInventory.Margin = New Padding(6)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(110, 40)
        btnInventory.TabIndex = 3
        btnInventory.Text = "Tồn kho 📊"
        ' 
        ' btnImport
        ' 
        btnImport.FlatStyle = FlatStyle.Flat
        btnImport.Font = New Font("Segoe UI", 9.0F)
        btnImport.Location = New Point(544, 16)
        btnImport.Margin = New Padding(6)
        btnImport.Name = "btnImport"
        btnImport.Size = New Size(110, 40)
        btnImport.TabIndex = 4
        btnImport.Text = "Nhập kho 📥"
        ' 
        ' btnExport
        ' 
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.Font = New Font("Segoe UI", 9.0F)
        btnExport.Location = New Point(666, 16)
        btnExport.Margin = New Padding(6)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(110, 40)
        btnExport.TabIndex = 5
        btnExport.Text = "Xuất kho  📤"
        ' 
        ' btnStatistics
        ' 
        btnStatistics.FlatStyle = FlatStyle.Flat
        btnStatistics.Font = New Font("Segoe UI", 9.0F)
        btnStatistics.Location = New Point(788, 16)
        btnStatistics.Margin = New Padding(6)
        btnStatistics.Name = "btnStatistics"
        btnStatistics.Size = New Size(110, 40)
        btnStatistics.TabIndex = 6
        btnStatistics.Text = "Báo cáo 📈"
        ' 
        ' BtnLogout
        ' 
        BtnLogout.FlatStyle = FlatStyle.Flat
        BtnLogout.Font = New Font("Segoe UI", 9.0F)
        BtnLogout.Location = New Point(910, 16)
        BtnLogout.Margin = New Padding(6)
        BtnLogout.Name = "BtnLogout"
        BtnLogout.Size = New Size(91, 40)
        BtnLogout.TabIndex = 8
        BtnLogout.Text = "Đăng xuất 🚪"
        ' 
        ' contentPanel
        ' 
        contentPanel.Dock = DockStyle.Fill
        contentPanel.Location = New Point(0, 70)
        contentPanel.Name = "contentPanel"
        contentPanel.Size = New Size(1111, 328)
        contentPanel.TabIndex = 2
        ' 
        ' MainForm
        ' 
        BackColor = Color.FromArgb(CByte(102), CByte(102), CByte(255))
        ClientSize = New Size(1111, 398)
        Controls.Add(contentPanel)
        Controls.Add(headerPanel)
        Controls.Add(menuStrip1)
        IsMdiContainer = True
        MainMenuStrip = menuStrip1
        Name = "MainForm"
        Text = "Warehouse Management"
        WindowState = FormWindowState.Maximized
        menuStrip1.ResumeLayout(False)
        menuStrip1.PerformLayout()
        headerPanel.ResumeLayout(False)
        ResumeLayout(False)

    End Sub


End Class
