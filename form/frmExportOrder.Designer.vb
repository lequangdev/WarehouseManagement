<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmExportOrder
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
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
        grpExport = New GroupBox()
        tblHeader = New TableLayoutPanel()
        lblCustomer = New Label()
        cboCustomer = New ComboBox()
        lblDate = New Label()
        dtpDate = New DateTimePicker()
        Button1 = New Button()
        pnlProduct = New Panel()
        lblProduct = New Label()
        cboProduct = New ComboBox()
        lblAvailable = New Label()
        lblAvailableVal = New Label()
        lblQuantity = New Label()
        numQuantity = New NumericUpDown()
        lblUnitPrice = New Label()
        txtUnitPrice = New TextBox()
        btnAddItem = New Button()
        btnRemoveItem = New Button()
        dgvExportItems = New DataGridView()
        pnlFooter = New Panel()
        lblTotalText = New Label()
        lblTotal = New Label()
        btnSave = New Button()
        btnPrint = New Button()
        btnCancel = New Button()
        grpExport.SuspendLayout()
        tblHeader.SuspendLayout()
        pnlProduct.SuspendLayout()
        CType(numQuantity, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvExportItems, ComponentModel.ISupportInitialize).BeginInit()
        pnlFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpExport
        ' 
        grpExport.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        grpExport.BackColor = Color.FromArgb(CByte(245), CByte(249), CByte(253))
        grpExport.Controls.Add(tblHeader)
        grpExport.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold)
        grpExport.ForeColor = Color.FromArgb(CByte(15), CByte(45), CByte(80))
        grpExport.Location = New Point(14, 16)
        grpExport.Margin = New Padding(3, 4, 3, 4)
        grpExport.Name = "grpExport"
        grpExport.Padding = New Padding(3, 4, 3, 4)
        grpExport.Size = New Size(887, 107)
        grpExport.TabIndex = 0
        grpExport.TabStop = False
        grpExport.Text = "Thông tin phiếu xuất"
        ' 
        ' tblHeader
        ' 
        tblHeader.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        tblHeader.BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        tblHeader.ColumnCount = 6
        tblHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 91.0F))
        tblHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3300056F))
        tblHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.6666679F))
        tblHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 57.0F))
        tblHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.670002F))
        tblHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        tblHeader.Controls.Add(lblCustomer, 0, 0)
        tblHeader.Controls.Add(cboCustomer, 1, 0)
        tblHeader.Controls.Add(lblDate, 3, 0)
        tblHeader.Controls.Add(dtpDate, 4, 0)
        tblHeader.Controls.Add(Button1, 2, 0)
        tblHeader.Location = New Point(3, 33)
        tblHeader.Margin = New Padding(3, 4, 3, 4)
        tblHeader.Name = "tblHeader"
        tblHeader.Padding = New Padding(9, 11, 9, 11)
        tblHeader.RowCount = 1
        tblHeader.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tblHeader.Size = New Size(880, 69)
        tblHeader.TabIndex = 0
        ' 
        ' lblCustomer
        ' 
        lblCustomer.Anchor = AnchorStyles.Left
        lblCustomer.AutoSize = True
        lblCustomer.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCustomer.ForeColor = Color.White
        lblCustomer.Location = New Point(12, 14)
        lblCustomer.Name = "lblCustomer"
        lblCustomer.Size = New Size(56, 40)
        lblCustomer.TabIndex = 0
        lblCustomer.Text = "Khách hàng"
        ' 
        ' cboCustomer
        ' 
        cboCustomer.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList
        cboCustomer.FlatStyle = FlatStyle.Flat
        cboCustomer.Font = New Font("Segoe UI", 9.0F)
        cboCustomer.Location = New Point(103, 20)
        cboCustomer.Margin = New Padding(3, 4, 3, 4)
        cboCustomer.Name = "cboCustomer"
        cboCustomer.Size = New Size(231, 28)
        cboCustomer.TabIndex = 1
        ' 
        ' lblDate
        ' 
        lblDate.Anchor = AnchorStyles.Left
        lblDate.AutoSize = True
        lblDate.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDate.ForeColor = Color.White
        lblDate.Location = New Point(459, 24)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(46, 20)
        lblDate.TabIndex = 2
        lblDate.Text = "Ngày"
        ' 
        ' dtpDate
        ' 
        dtpDate.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        dtpDate.Font = New Font("Segoe UI", 9.0F)
        dtpDate.Format = DateTimePickerFormat.Short
        dtpDate.Location = New Point(516, 21)
        dtpDate.Margin = New Padding(3, 4, 3, 4)
        dtpDate.Name = "dtpDate"
        dtpDate.Size = New Size(113, 27)
        dtpDate.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(340, 15)
        Button1.Margin = New Padding(3, 4, 3, 4)
        Button1.Name = "Button1"
        Button1.Size = New Size(93, 39)
        Button1.TabIndex = 10
        Button1.Text = "Làm mới ↻"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' pnlProduct
        ' 
        pnlProduct.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlProduct.Controls.Add(lblProduct)
        pnlProduct.Controls.Add(cboProduct)
        pnlProduct.Controls.Add(lblAvailable)
        pnlProduct.Controls.Add(lblAvailableVal)
        pnlProduct.Controls.Add(lblQuantity)
        pnlProduct.Controls.Add(numQuantity)
        pnlProduct.Controls.Add(lblUnitPrice)
        pnlProduct.Controls.Add(txtUnitPrice)
        pnlProduct.Controls.Add(btnAddItem)
        pnlProduct.Controls.Add(btnRemoveItem)
        pnlProduct.Location = New Point(14, 131)
        pnlProduct.Margin = New Padding(3, 4, 3, 4)
        pnlProduct.Name = "pnlProduct"
        pnlProduct.Size = New Size(887, 64)
        pnlProduct.TabIndex = 1
        ' 
        ' lblProduct
        ' 
        lblProduct.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblProduct.ForeColor = Color.White
        lblProduct.Location = New Point(9, 19)
        lblProduct.Name = "lblProduct"
        lblProduct.Size = New Size(91, 31)
        lblProduct.TabIndex = 0
        lblProduct.Text = "Sản phẩm"
        lblProduct.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cboProduct
        ' 
        cboProduct.DropDownStyle = ComboBoxStyle.DropDownList
        cboProduct.FlatStyle = FlatStyle.Flat
        cboProduct.Font = New Font("Segoe UI", 9.0F)
        cboProduct.Location = New Point(107, 19)
        cboProduct.Margin = New Padding(3, 4, 3, 4)
        cboProduct.Name = "cboProduct"
        cboProduct.Size = New Size(297, 28)
        cboProduct.TabIndex = 1
        ' 
        ' lblAvailable
        ' 
        lblAvailable.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblAvailable.ForeColor = Color.White
        lblAvailable.Location = New Point(411, 17)
        lblAvailable.Name = "lblAvailable"
        lblAvailable.Size = New Size(103, 31)
        lblAvailable.TabIndex = 2
        lblAvailable.Text = "Tồn hiện có"
        lblAvailable.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAvailableVal
        ' 
        lblAvailableVal.Font = New Font("Segoe UI", 9.0F)
        lblAvailableVal.ForeColor = Color.White
        lblAvailableVal.Location = New Point(520, 17)
        lblAvailableVal.Name = "lblAvailableVal"
        lblAvailableVal.Size = New Size(69, 31)
        lblAvailableVal.TabIndex = 3
        lblAvailableVal.Text = "0"
        lblAvailableVal.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblQuantity
        ' 
        lblQuantity.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantity.ForeColor = Color.White
        lblQuantity.Location = New Point(595, 19)
        lblQuantity.Name = "lblQuantity"
        lblQuantity.Size = New Size(69, 31)
        lblQuantity.TabIndex = 4
        lblQuantity.Text = "Số lượng"
        lblQuantity.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numQuantity
        ' 
        numQuantity.Font = New Font("Segoe UI", 9.0F)
        numQuantity.Location = New Point(680, 17)
        numQuantity.Margin = New Padding(3, 4, 3, 4)
        numQuantity.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numQuantity.Name = "numQuantity"
        numQuantity.Size = New Size(69, 27)
        numQuantity.TabIndex = 5
        numQuantity.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' lblUnitPrice
        ' 
        lblUnitPrice.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblUnitPrice.ForeColor = Color.White
        lblUnitPrice.Location = New Point(752, 17)
        lblUnitPrice.Name = "lblUnitPrice"
        lblUnitPrice.Size = New Size(69, 31)
        lblUnitPrice.TabIndex = 6
        lblUnitPrice.Text = "Đơn giá"
        lblUnitPrice.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtUnitPrice
        ' 
        txtUnitPrice.BorderStyle = BorderStyle.FixedSingle
        txtUnitPrice.Font = New Font("Segoe UI", 9.0F)
        txtUnitPrice.Location = New Point(827, 17)
        txtUnitPrice.Margin = New Padding(3, 4, 3, 4)
        txtUnitPrice.Name = "txtUnitPrice"
        txtUnitPrice.Size = New Size(91, 27)
        txtUnitPrice.TabIndex = 7
        ' 
        ' btnAddItem
        ' 
        btnAddItem.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnAddItem.FlatAppearance.BorderSize = 0
        btnAddItem.FlatStyle = FlatStyle.Flat
        btnAddItem.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnAddItem.ForeColor = Color.White
        btnAddItem.Location = New Point(936, 16)
        btnAddItem.Margin = New Padding(3, 4, 3, 4)
        btnAddItem.Name = "btnAddItem"
        btnAddItem.Size = New Size(86, 32)
        btnAddItem.TabIndex = 8
        btnAddItem.Text = "Thêm ➕"
        btnAddItem.UseVisualStyleBackColor = False
        ' 
        ' btnRemoveItem
        ' 
        btnRemoveItem.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnRemoveItem.FlatAppearance.BorderSize = 0
        btnRemoveItem.FlatStyle = FlatStyle.Flat
        btnRemoveItem.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnRemoveItem.ForeColor = Color.White
        btnRemoveItem.Location = New Point(1029, 15)
        btnRemoveItem.Margin = New Padding(3, 4, 3, 4)
        btnRemoveItem.Name = "btnRemoveItem"
        btnRemoveItem.Size = New Size(86, 33)
        btnRemoveItem.TabIndex = 9
        btnRemoveItem.Text = "Xóa 🚮"
        btnRemoveItem.UseVisualStyleBackColor = False
        ' 
        ' dgvExportItems
        ' 
        dgvExportItems.AllowUserToAddRows = False
        DataGridViewCellStyle5.BackColor = Color.FromArgb(CByte(8), CByte(38), CByte(70))
        dgvExportItems.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        dgvExportItems.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvExportItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvExportItems.BackgroundColor = Color.FromArgb(CByte(8), CByte(25), CByte(45))
        dgvExportItems.BorderStyle = BorderStyle.None
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.FromArgb(CByte(3), CByte(30), CByte(60))
        DataGridViewCellStyle6.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        DataGridViewCellStyle6.ForeColor = Color.White
        DataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.True
        dgvExportItems.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        dgvExportItems.ColumnHeadersHeight = 40
        DataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = SystemColors.Window
        DataGridViewCellStyle7.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle7.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(CByte(20), CByte(90), CByte(160))
        DataGridViewCellStyle7.SelectionForeColor = Color.White
        DataGridViewCellStyle7.WrapMode = DataGridViewTriState.False
        dgvExportItems.DefaultCellStyle = DataGridViewCellStyle7
        dgvExportItems.EnableHeadersVisualStyles = False
        dgvExportItems.GridColor = Color.FromArgb(CByte(20), CByte(60), CByte(100))
        dgvExportItems.Location = New Point(14, 203)
        dgvExportItems.Margin = New Padding(3, 4, 3, 4)
        dgvExportItems.MultiSelect = False
        dgvExportItems.Name = "dgvExportItems"
        dgvExportItems.RowHeadersVisible = False
        dgvExportItems.RowHeadersWidth = 51
        DataGridViewCellStyle8.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        DataGridViewCellStyle8.ForeColor = Color.White
        dgvExportItems.RowsDefaultCellStyle = DataGridViewCellStyle8
        dgvExportItems.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        dgvExportItems.RowTemplate.DefaultCellStyle.ForeColor = Color.White
        dgvExportItems.RowTemplate.Height = 36
        dgvExportItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvExportItems.Size = New Size(887, 307)
        dgvExportItems.TabIndex = 2
        ' 
        ' pnlFooter
        ' 
        pnlFooter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlFooter.Controls.Add(lblTotalText)
        pnlFooter.Controls.Add(lblTotal)
        pnlFooter.Controls.Add(btnSave)
        pnlFooter.Controls.Add(btnPrint)
        pnlFooter.Controls.Add(btnCancel)
        pnlFooter.Location = New Point(14, 517)
        pnlFooter.Margin = New Padding(3, 4, 3, 4)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(887, 67)
        pnlFooter.TabIndex = 3
        ' 
        ' lblTotalText
        ' 
        lblTotalText.Anchor = AnchorStyles.Left
        lblTotalText.AutoSize = True
        lblTotalText.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTotalText.ForeColor = Color.White
        lblTotalText.Location = New Point(9, 24)
        lblTotalText.Name = "lblTotalText"
        lblTotalText.Size = New Size(45, 20)
        lblTotalText.TabIndex = 0
        lblTotalText.Text = "Tổng"
        ' 
        ' lblTotal
        ' 
        lblTotal.Anchor = AnchorStyles.Left
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTotal.ForeColor = Color.Yellow
        lblTotal.Location = New Point(55, 24)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(40, 20)
        lblTotal.TabIndex = 1
        lblTotal.Text = "0.00"
        ' 
        ' btnSave
        ' 
        btnSave.Anchor = AnchorStyles.Right
        btnSave.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(587, 17)
        btnSave.Margin = New Padding(3, 4, 3, 4)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(86, 33)
        btnSave.TabIndex = 2
        btnSave.Text = "Lưu 💾"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.Anchor = AnchorStyles.Right
        btnPrint.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnPrint.FlatAppearance.BorderSize = 0
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(680, 17)
        btnPrint.Margin = New Padding(3, 4, 3, 4)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(86, 33)
        btnPrint.TabIndex = 3
        btnPrint.Text = "In 🖨️"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.Anchor = AnchorStyles.Right
        btnCancel.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnCancel.ForeColor = Color.White
        btnCancel.Location = New Point(773, 17)
        btnCancel.Margin = New Padding(3, 4, 3, 4)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(86, 33)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Hủy ⛔"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' frmExportOrder
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        ClientSize = New Size(914, 600)
        ControlBox = False
        Controls.Add(pnlFooter)
        Controls.Add(dgvExportItems)
        Controls.Add(pnlProduct)
        Controls.Add(grpExport)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmExportOrder"
        ShowIcon = False
        Text = "Quản lý xuất kho"
        grpExport.ResumeLayout(False)
        tblHeader.ResumeLayout(False)
        tblHeader.PerformLayout()
        pnlProduct.ResumeLayout(False)
        pnlProduct.PerformLayout()
        CType(numQuantity, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvExportItems, ComponentModel.ISupportInitialize).EndInit()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents grpExport As GroupBox
    Friend WithEvents tblHeader As TableLayoutPanel
    Friend WithEvents lblCustomer As Label
    Friend WithEvents cboCustomer As ComboBox
    Friend WithEvents lblDate As Label
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents pnlProduct As Panel
    Friend WithEvents lblProduct As Label
    Friend WithEvents cboProduct As ComboBox
    Friend WithEvents lblAvailable As Label
    Friend WithEvents lblAvailableVal As Label
    Friend WithEvents lblQuantity As Label
    Friend WithEvents numQuantity As NumericUpDown
    Friend WithEvents lblUnitPrice As Label
    Friend WithEvents txtUnitPrice As TextBox
    Friend WithEvents btnAddItem As Button
    Friend WithEvents btnRemoveItem As Button
    Friend WithEvents dgvExportItems As DataGridView
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents lblTotalText As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents Button1 As Button

End Class
