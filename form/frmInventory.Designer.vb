<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInventory
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        txtSearch = New TextBox()
        btnSearch = New Button()
        btnRefresh = New Button()
        dgvInventory = New DataGridView()
        grpAdjust = New GroupBox()
        lblAdjProduct = New Label()
        cboAdjProduct = New ComboBox()
        lblAdjQuantity = New Label()
        numAdjQuantity = New NumericUpDown()
        lblAdjReason = New Label()
        txtAdjReason = New TextBox()
        btnApplyAdjust = New Button()
        lblThreshold = New Label()
        numThreshold = New NumericUpDown()
        btnLowStock = New Button()
        CType(dgvInventory, ComponentModel.ISupportInitialize).BeginInit()
        grpAdjust.SuspendLayout()
        CType(numAdjQuantity, ComponentModel.ISupportInitialize).BeginInit()
        CType(numThreshold, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtSearch
        ' 
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Font = New Font("Segoe UI", 9F)
        txtSearch.Location = New Point(14, 16)
        txtSearch.Margin = New Padding(3, 4, 3, 4)
        txtSearch.Multiline = True
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(685, 30)
        txtSearch.TabIndex = 0
        ' 
        ' btnSearch
        ' 
        btnSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSearch.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnSearch.FlatAppearance.BorderSize = 0
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnSearch.ForeColor = Color.White
        btnSearch.Location = New Point(706, 15)
        btnSearch.Margin = New Padding(3, 4, 3, 4)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(86, 31)
        btnSearch.TabIndex = 1
        btnSearch.Text = "Tìm 🔍"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.BackColor = Color.FromArgb(CByte(10), CByte(102), CByte(210))
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(799, 15)
        btnRefresh.Margin = New Padding(3, 4, 3, 4)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(102, 31)
        btnRefresh.TabIndex = 2
        btnRefresh.Text = "Làm mới ↻"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' dgvInventory
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(8), CByte(38), CByte(70))
        dgvInventory.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvInventory.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvInventory.BackgroundColor = Color.FromArgb(CByte(8), CByte(25), CByte(45))
        dgvInventory.BorderStyle = BorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(3), CByte(30), CByte(60))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvInventory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvInventory.ColumnHeadersHeight = 40
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Window
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(20), CByte(90), CByte(160))
        DataGridViewCellStyle3.SelectionForeColor = Color.White
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvInventory.DefaultCellStyle = DataGridViewCellStyle3
        dgvInventory.EnableHeadersVisualStyles = False
        dgvInventory.GridColor = Color.FromArgb(CByte(20), CByte(60), CByte(100))
        dgvInventory.Location = New Point(14, 54)
        dgvInventory.Margin = New Padding(3, 4, 3, 4)
        dgvInventory.MultiSelect = False
        dgvInventory.Name = "dgvInventory"
        dgvInventory.RowHeadersVisible = False
        dgvInventory.RowHeadersWidth = 51
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        DataGridViewCellStyle4.ForeColor = Color.White
        dgvInventory.RowsDefaultCellStyle = DataGridViewCellStyle4
        dgvInventory.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        dgvInventory.RowTemplate.DefaultCellStyle.ForeColor = Color.White
        dgvInventory.RowTemplate.Height = 36
        dgvInventory.Size = New Size(887, 432)
        dgvInventory.TabIndex = 3
        ' 
        ' grpAdjust
        ' 
        grpAdjust.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        grpAdjust.BackColor = Color.WhiteSmoke
        grpAdjust.Controls.Add(lblAdjProduct)
        grpAdjust.Controls.Add(cboAdjProduct)
        grpAdjust.Controls.Add(lblAdjQuantity)
        grpAdjust.Controls.Add(numAdjQuantity)
        grpAdjust.Controls.Add(lblAdjReason)
        grpAdjust.Controls.Add(txtAdjReason)
        grpAdjust.Controls.Add(btnApplyAdjust)
        grpAdjust.Controls.Add(lblThreshold)
        grpAdjust.Controls.Add(numThreshold)
        grpAdjust.Controls.Add(btnLowStock)
        grpAdjust.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        grpAdjust.ForeColor = Color.FromArgb(CByte(15), CByte(45), CByte(80))
        grpAdjust.Location = New Point(14, 507)
        grpAdjust.Margin = New Padding(3, 4, 3, 4)
        grpAdjust.Name = "grpAdjust"
        grpAdjust.Padding = New Padding(10)
        grpAdjust.Size = New Size(887, 107)
        grpAdjust.TabIndex = 4
        grpAdjust.TabStop = False
        grpAdjust.Text = "Điều chỉnh tồn kho"
        ' 
        ' lblAdjProduct
        ' 
        lblAdjProduct.Anchor = AnchorStyles.Left
        lblAdjProduct.Font = New Font("Segoe UI", 9F)
        lblAdjProduct.ForeColor = Color.FromArgb(CByte(30), CByte(70), CByte(120))
        lblAdjProduct.Location = New Point(11, 29)
        lblAdjProduct.Name = "lblAdjProduct"
        lblAdjProduct.Size = New Size(91, 23)
        lblAdjProduct.TabIndex = 0
        lblAdjProduct.Text = "Sản phẩm"
        lblAdjProduct.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cboAdjProduct
        ' 
        cboAdjProduct.DropDownStyle = ComboBoxStyle.DropDownList
        cboAdjProduct.FlatStyle = FlatStyle.Flat
        cboAdjProduct.Font = New Font("Segoe UI", 9F)
        cboAdjProduct.Location = New Point(110, 29)
        cboAdjProduct.Margin = New Padding(3, 4, 3, 4)
        cboAdjProduct.Name = "cboAdjProduct"
        cboAdjProduct.Size = New Size(251, 23)
        cboAdjProduct.TabIndex = 1
        ' 
        ' lblAdjQuantity
        ' 
        lblAdjQuantity.Anchor = AnchorStyles.Left
        lblAdjQuantity.Font = New Font("Segoe UI", 9F)
        lblAdjQuantity.ForeColor = Color.FromArgb(CByte(30), CByte(70), CByte(120))
        lblAdjQuantity.Location = New Point(368, 29)
        lblAdjQuantity.Name = "lblAdjQuantity"
        lblAdjQuantity.Size = New Size(103, 23)
        lblAdjQuantity.TabIndex = 2
        lblAdjQuantity.Text = "Số lượng (+/-)"
        lblAdjQuantity.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numAdjQuantity
        ' 
        numAdjQuantity.Font = New Font("Segoe UI", 9F)
        numAdjQuantity.Location = New Point(478, 29)
        numAdjQuantity.Margin = New Padding(3, 4, 3, 4)
        numAdjQuantity.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        numAdjQuantity.Minimum = New Decimal(New Integer() {1000000, 0, 0, Integer.MinValue})
        numAdjQuantity.Name = "numAdjQuantity"
        numAdjQuantity.Size = New Size(91, 23)
        numAdjQuantity.TabIndex = 3
        ' 
        ' lblAdjReason
        ' 
        lblAdjReason.Anchor = AnchorStyles.Left
        lblAdjReason.Font = New Font("Segoe UI", 9F)
        lblAdjReason.ForeColor = Color.FromArgb(CByte(30), CByte(70), CByte(120))
        lblAdjReason.Location = New Point(578, 29)
        lblAdjReason.Name = "lblAdjReason"
        lblAdjReason.Size = New Size(57, 23)
        lblAdjReason.TabIndex = 4
        lblAdjReason.Text = "Lý do"
        lblAdjReason.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtAdjReason
        ' 
        txtAdjReason.BorderStyle = BorderStyle.FixedSingle
        txtAdjReason.Font = New Font("Segoe UI", 9F)
        txtAdjReason.Location = New Point(642, 29)
        txtAdjReason.Margin = New Padding(3, 4, 3, 4)
        txtAdjReason.Multiline = True
        txtAdjReason.Name = "txtAdjReason"
        txtAdjReason.Size = New Size(151, 66)
        txtAdjReason.TabIndex = 5
        ' 
        ' btnApplyAdjust
        ' 
        btnApplyAdjust.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnApplyAdjust.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnApplyAdjust.FlatAppearance.BorderSize = 0
        btnApplyAdjust.FlatStyle = FlatStyle.Flat
        btnApplyAdjust.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnApplyAdjust.ForeColor = Color.White
        btnApplyAdjust.Location = New Point(799, 29)
        btnApplyAdjust.Margin = New Padding(3, 4, 3, 4)
        btnApplyAdjust.Name = "btnApplyAdjust"
        btnApplyAdjust.Size = New Size(85, 31)
        btnApplyAdjust.TabIndex = 6
        btnApplyAdjust.Text = "Áp dụng " & ChrW(55357) & ChrW(57042)
        btnApplyAdjust.UseVisualStyleBackColor = False
        ' 
        ' lblThreshold
        ' 
        lblThreshold.Anchor = AnchorStyles.Left
        lblThreshold.Font = New Font("Segoe UI", 9F)
        lblThreshold.ForeColor = Color.FromArgb(CByte(30), CByte(70), CByte(120))
        lblThreshold.Location = New Point(11, 64)
        lblThreshold.Name = "lblThreshold"
        lblThreshold.Size = New Size(137, 23)
        lblThreshold.TabIndex = 7
        lblThreshold.Text = "Ngưỡng cảnh báo (<=)"
        lblThreshold.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numThreshold
        ' 
        numThreshold.Font = New Font("Segoe UI", 9F)
        numThreshold.Location = New Point(155, 64)
        numThreshold.Margin = New Padding(3, 4, 3, 4)
        numThreshold.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        numThreshold.Name = "numThreshold"
        numThreshold.Size = New Size(91, 23)
        numThreshold.TabIndex = 8
        numThreshold.Value = New Decimal(New Integer() {10, 0, 0, 0})
        ' 
        ' btnLowStock
        ' 
        btnLowStock.BackColor = Color.FromArgb(CByte(10), CByte(102), CByte(210))
        btnLowStock.FlatAppearance.BorderSize = 0
        btnLowStock.FlatStyle = FlatStyle.Flat
        btnLowStock.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnLowStock.ForeColor = Color.White
        btnLowStock.Location = New Point(254, 64)
        btnLowStock.Margin = New Padding(3, 4, 3, 4)
        btnLowStock.Name = "btnLowStock"
        btnLowStock.Size = New Size(137, 31)
        btnLowStock.TabIndex = 9
        btnLowStock.Text = "hàng sắp hết"
        btnLowStock.UseVisualStyleBackColor = False
        ' 
        ' frmInventory
        ' 
        BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        ClientSize = New Size(914, 629)
        ControlBox = False
        Controls.Add(grpAdjust)
        Controls.Add(dgvInventory)
        Controls.Add(btnRefresh)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmInventory"
        ShowIcon = False
        Text = "Quản lý tồn kho"
        CType(dgvInventory, ComponentModel.ISupportInitialize).EndInit()
        grpAdjust.ResumeLayout(False)
        grpAdjust.PerformLayout()
        CType(numAdjQuantity, ComponentModel.ISupportInitialize).EndInit()
        CType(numThreshold, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvInventory As DataGridView
    Friend WithEvents grpAdjust As GroupBox
    Friend WithEvents lblAdjProduct As Label
    Friend WithEvents cboAdjProduct As ComboBox
    Friend WithEvents lblAdjQuantity As Label
    Friend WithEvents numAdjQuantity As NumericUpDown
    Friend WithEvents lblAdjReason As Label
    Friend WithEvents txtAdjReason As TextBox
    Friend WithEvents btnApplyAdjust As Button
    Friend WithEvents lblThreshold As Label
    Friend WithEvents numThreshold As NumericUpDown
    Friend WithEvents btnLowStock As Button

End Class
