<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmStatistics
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
        grpFilters = New GroupBox()
        Panel1 = New Panel()
        cboReportType = New ComboBox()
        lblFilter = New Label()
        btnExportExcel = New Button()
        cboImportExportFilter = New ComboBox()
        btnGenerate = New Button()
        lblFrom = New Label()
        lblReportType = New Label()
        dtpFrom = New DateTimePicker()
        dtpTo = New DateTimePicker()
        lblTo = New Label()
        dgvReport = New DataGridView()
        pnlChart = New Panel()
        pnlFooter = New Panel()
        lblTotalRevenue = New Label()
        lblTotalExport = New Label()
        lblTotalImport = New Label()
        grpFilters.SuspendLayout()
        Panel1.SuspendLayout()
        CType(dgvReport, ComponentModel.ISupportInitialize).BeginInit()
        pnlFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpFilters
        ' 
        grpFilters.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        grpFilters.BackColor = Color.FromArgb(CByte(245), CByte(249), CByte(253))
        grpFilters.Controls.Add(Panel1)
        grpFilters.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        grpFilters.ForeColor = Color.FromArgb(CByte(15), CByte(45), CByte(80))
        grpFilters.Location = New Point(14, 16)
        grpFilters.Margin = New Padding(3, 4, 3, 4)
        grpFilters.Name = "grpFilters"
        grpFilters.Padding = New Padding(10, 11, 10, 11)
        grpFilters.Size = New Size(1071, 96)
        grpFilters.TabIndex = 0
        grpFilters.TabStop = False
        grpFilters.Text = "Bộ lọc - Thống kê"
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Panel1.BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        Panel1.Controls.Add(cboReportType)
        Panel1.Controls.Add(lblFilter)
        Panel1.Controls.Add(btnExportExcel)
        Panel1.Controls.Add(cboImportExportFilter)
        Panel1.Controls.Add(btnGenerate)
        Panel1.Controls.Add(lblFrom)
        Panel1.Controls.Add(lblReportType)
        Panel1.Controls.Add(dtpFrom)
        Panel1.Controls.Add(dtpTo)
        Panel1.Controls.Add(lblTo)
        Panel1.Location = New Point(3, 29)
        Panel1.Margin = New Padding(3, 4, 3, 4)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1064, 63)
        Panel1.TabIndex = 10
        ' 
        ' cboReportType
        ' 
        cboReportType.DropDownStyle = ComboBoxStyle.DropDownList
        cboReportType.FlatStyle = FlatStyle.Flat
        cboReportType.Font = New Font("Segoe UI", 9F)
        cboReportType.Items.AddRange(New Object() {"Doanh thu", "Tồn kho", "Nhập - Xuất"})
        cboReportType.Location = New Point(470, 11)
        cboReportType.Margin = New Padding(3, 4, 3, 4)
        cboReportType.Name = "cboReportType"
        cboReportType.Size = New Size(116, 28)
        cboReportType.TabIndex = 5
        ' 
        ' lblFilter
        ' 
        lblFilter.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblFilter.ForeColor = Color.White
        lblFilter.Location = New Point(593, 11)
        lblFilter.Name = "lblFilter"
        lblFilter.Size = New Size(34, 31)
        lblFilter.TabIndex = 9
        lblFilter.Text = "Lọc"
        lblFilter.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnExportExcel
        ' 
        btnExportExcel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportExcel.BackColor = Color.FromArgb(CByte(10), CByte(102), CByte(210))
        btnExportExcel.FlatAppearance.BorderSize = 0
        btnExportExcel.FlatStyle = FlatStyle.Flat
        btnExportExcel.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnExportExcel.ForeColor = Color.White
        btnExportExcel.Location = New Point(948, 9)
        btnExportExcel.Margin = New Padding(3, 4, 3, 4)
        btnExportExcel.Name = "btnExportExcel"
        btnExportExcel.Size = New Size(113, 33)
        btnExportExcel.TabIndex = 7
        btnExportExcel.Text = "Xuất Excel 📤"
        btnExportExcel.UseVisualStyleBackColor = False
        ' 
        ' cboImportExportFilter
        ' 
        cboImportExportFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cboImportExportFilter.FlatStyle = FlatStyle.Flat
        cboImportExportFilter.Font = New Font("Segoe UI", 9F)
        cboImportExportFilter.FormattingEnabled = True
        cboImportExportFilter.Items.AddRange(New Object() {"Tất cả", "Nhập kho", "Xuất kho"})
        cboImportExportFilter.Location = New Point(634, 11)
        cboImportExportFilter.Margin = New Padding(3, 4, 3, 4)
        cboImportExportFilter.Name = "cboImportExportFilter"
        cboImportExportFilter.Size = New Size(137, 28)
        cboImportExportFilter.TabIndex = 8
        ' 
        ' btnGenerate
        ' 
        btnGenerate.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnGenerate.BackColor = Color.FromArgb(CByte(14), CByte(120), CByte(255))
        btnGenerate.FlatAppearance.BorderSize = 0
        btnGenerate.FlatStyle = FlatStyle.Flat
        btnGenerate.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnGenerate.ForeColor = Color.White
        btnGenerate.Location = New Point(834, 8)
        btnGenerate.Margin = New Padding(3, 4, 3, 4)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(108, 33)
        btnGenerate.TabIndex = 6
        btnGenerate.Text = "Thống kê 📈"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' lblFrom
        ' 
        lblFrom.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblFrom.ForeColor = Color.White
        lblFrom.Location = New Point(3, 11)
        lblFrom.Name = "lblFrom"
        lblFrom.Size = New Size(31, 31)
        lblFrom.TabIndex = 0
        lblFrom.Text = "Từ"
        lblFrom.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblReportType
        ' 
        lblReportType.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblReportType.ForeColor = Color.White
        lblReportType.Location = New Point(371, 11)
        lblReportType.Name = "lblReportType"
        lblReportType.Size = New Size(91, 31)
        lblReportType.TabIndex = 4
        lblReportType.Text = "Loại báo cáo"
        lblReportType.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' dtpFrom
        ' 
        dtpFrom.Font = New Font("Segoe UI", 9F)
        dtpFrom.Format = DateTimePickerFormat.Short
        dtpFrom.Location = New Point(39, 11)
        dtpFrom.Margin = New Padding(3, 4, 3, 4)
        dtpFrom.Name = "dtpFrom"
        dtpFrom.Size = New Size(125, 27)
        dtpFrom.TabIndex = 1
        ' 
        ' dtpTo
        ' 
        dtpTo.Font = New Font("Segoe UI", 9F)
        dtpTo.Format = DateTimePickerFormat.Short
        dtpTo.Location = New Point(234, 11)
        dtpTo.Margin = New Padding(3, 4, 3, 4)
        dtpTo.Name = "dtpTo"
        dtpTo.Size = New Size(125, 27)
        dtpTo.TabIndex = 3
        ' 
        ' lblTo
        ' 
        lblTo.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTo.ForeColor = Color.White
        lblTo.Location = New Point(187, 11)
        lblTo.Name = "lblTo"
        lblTo.Size = New Size(40, 31)
        lblTo.TabIndex = 2
        lblTo.Text = "Đến"
        lblTo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' dgvReport
        ' 
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(8), CByte(38), CByte(70))
        dgvReport.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvReport.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReport.BackgroundColor = Color.FromArgb(CByte(8), CByte(25), CByte(45))
        dgvReport.BorderStyle = BorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(3), CByte(30), CByte(60))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvReport.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvReport.ColumnHeadersHeight = 40
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Window
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(20), CByte(90), CByte(160))
        DataGridViewCellStyle3.SelectionForeColor = Color.White
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvReport.DefaultCellStyle = DataGridViewCellStyle3
        dgvReport.EnableHeadersVisualStyles = False
        dgvReport.GridColor = Color.FromArgb(CByte(20), CByte(60), CByte(100))
        dgvReport.Location = New Point(14, 120)
        dgvReport.Margin = New Padding(3, 4, 3, 4)
        dgvReport.MultiSelect = False
        dgvReport.Name = "dgvReport"
        dgvReport.RowHeadersVisible = False
        dgvReport.RowHeadersWidth = 51
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        DataGridViewCellStyle4.ForeColor = Color.White
        dgvReport.RowsDefaultCellStyle = DataGridViewCellStyle4
        dgvReport.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(CByte(6), CByte(32), CByte(60))
        dgvReport.RowTemplate.DefaultCellStyle.ForeColor = Color.White
        dgvReport.RowTemplate.Height = 36
        dgvReport.Size = New Size(1071, 800)
        dgvReport.TabIndex = 1
        ' 
        ' pnlChart
        ' 
        pnlChart.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlChart.Location = New Point(14, 981)
        pnlChart.Margin = New Padding(3, 4, 3, 4)
        pnlChart.Name = "pnlChart"
        pnlChart.Size = New Size(1071, 344)
        pnlChart.TabIndex = 2
        ' 
        ' pnlFooter
        ' 
        pnlFooter.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlFooter.BackColor = Color.FromArgb(CByte(3), CByte(30), CByte(60))
        pnlFooter.Controls.Add(lblTotalRevenue)
        pnlFooter.Controls.Add(lblTotalExport)
        pnlFooter.Controls.Add(lblTotalImport)
        pnlFooter.Location = New Point(14, 920)
        pnlFooter.Margin = New Padding(3, 4, 3, 4)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(1071, 53)
        pnlFooter.TabIndex = 3
        pnlFooter.Visible = False
        ' 
        ' lblTotalRevenue
        ' 
        lblTotalRevenue.AutoSize = True
        lblTotalRevenue.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblTotalRevenue.ForeColor = Color.White
        lblTotalRevenue.Location = New Point(14, 13)
        lblTotalRevenue.Name = "lblTotalRevenue"
        lblTotalRevenue.Size = New Size(152, 23)
        lblTotalRevenue.TabIndex = 2
        lblTotalRevenue.Text = "Tổng doanh thu: 0"
        lblTotalRevenue.Visible = False
        ' 
        ' lblTotalExport
        ' 
        lblTotalExport.AutoSize = True
        lblTotalExport.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblTotalExport.ForeColor = Color.White
        lblTotalExport.Location = New Point(320, 13)
        lblTotalExport.Name = "lblTotalExport"
        lblTotalExport.Size = New Size(106, 23)
        lblTotalExport.TabIndex = 1
        lblTotalExport.Text = "Tổng xuất: 0"
        ' 
        ' lblTotalImport
        ' 
        lblTotalImport.AutoSize = True
        lblTotalImport.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblTotalImport.ForeColor = Color.White
        lblTotalImport.Location = New Point(14, 13)
        lblTotalImport.Name = "lblTotalImport"
        lblTotalImport.Size = New Size(111, 23)
        lblTotalImport.TabIndex = 0
        lblTotalImport.Text = "Tổng nhập: 0"
        ' 
        ' frmStatistics
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(90), CByte(148))
        ClientSize = New Size(1098, 1102)
        ControlBox = False
        Controls.Add(pnlFooter)
        Controls.Add(pnlChart)
        Controls.Add(dgvReport)
        Controls.Add(grpFilters)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmStatistics"
        ShowIcon = False
        Text = "Thống kê - Báo cáo"
        grpFilters.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        CType(dgvReport, ComponentModel.ISupportInitialize).EndInit()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents grpFilters As GroupBox
    Friend WithEvents lblFrom As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents lblTo As Label
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents lblReportType As Label
    Friend WithEvents cboReportType As ComboBox
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnExportExcel As Button
    Friend WithEvents dgvReport As DataGridView
    Friend WithEvents pnlChart As Panel
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents lblTotalImport As Label
    Friend WithEvents lblTotalExport As Label
    Friend WithEvents lblTotalRevenue As Label
    Friend WithEvents lblFilter As Label
    Friend WithEvents cboImportExportFilter As ComboBox
    Friend WithEvents Panel1 As Panel

End Class
