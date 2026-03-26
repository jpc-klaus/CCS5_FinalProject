<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMenuItems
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
        btnReturn = New Button()
        dgvMenuItems = New DataGridView()
        ComboBox1 = New ComboBox()
        lblItemName = New Label()
        Label1 = New Label()
        lblPrice = New Label()
        txtPriceBox = New TextBox()
        txtChangeItemName = New TextBox()
        lblChangeItemName = New Label()
        btnConfirm = New Button()
        lblMenu = New Label()
        CType(dgvMenuItems, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnReturn
        ' 
        btnReturn.Location = New Point(12, 12)
        btnReturn.Name = "btnReturn"
        btnReturn.Size = New Size(73, 63)
        btnReturn.TabIndex = 2
        btnReturn.Text = "Return"
        btnReturn.UseVisualStyleBackColor = True
        ' 
        ' dgvMenuItems
        ' 
        dgvMenuItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMenuItems.Location = New Point(243, 94)
        dgvMenuItems.Name = "dgvMenuItems"
        dgvMenuItems.Size = New Size(426, 514)
        dgvMenuItems.TabIndex = 3
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(19, 135)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(134, 23)
        ComboBox1.TabIndex = 4
        ' 
        ' lblItemName
        ' 
        lblItemName.AutoSize = True
        lblItemName.Location = New Point(19, 117)
        lblItemName.Name = "lblItemName"
        lblItemName.Size = New Size(69, 15)
        lblItemName.TabIndex = 5
        lblItemName.Text = "Item Name:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(151, 94)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 6
        ' 
        ' lblPrice
        ' 
        lblPrice.AutoSize = True
        lblPrice.Location = New Point(19, 266)
        lblPrice.Name = "lblPrice"
        lblPrice.Size = New Size(80, 15)
        lblPrice.TabIndex = 7
        lblPrice.Text = "Change Price:"
        ' 
        ' txtPriceBox
        ' 
        txtPriceBox.Location = New Point(19, 284)
        txtPriceBox.Name = "txtPriceBox"
        txtPriceBox.Size = New Size(134, 23)
        txtPriceBox.TabIndex = 8
        ' 
        ' txtChangeItemName
        ' 
        txtChangeItemName.Location = New Point(19, 231)
        txtChangeItemName.Name = "txtChangeItemName"
        txtChangeItemName.Size = New Size(134, 23)
        txtChangeItemName.TabIndex = 9
        ' 
        ' lblChangeItemName
        ' 
        lblChangeItemName.AutoSize = True
        lblChangeItemName.Location = New Point(19, 213)
        lblChangeItemName.Name = "lblChangeItemName"
        lblChangeItemName.Size = New Size(113, 15)
        lblChangeItemName.TabIndex = 10
        lblChangeItemName.Text = "Change Item Name:"
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Location = New Point(19, 342)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(134, 63)
        btnConfirm.TabIndex = 11
        btnConfirm.Text = "CONFIRM"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' lblMenu
        ' 
        lblMenu.Location = New Point(243, 60)
        lblMenu.Name = "lblMenu"
        lblMenu.Size = New Size(426, 15)
        lblMenu.TabIndex = 12
        lblMenu.Text = "MENU"
        lblMenu.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmMenuItems
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(707, 636)
        Controls.Add(lblMenu)
        Controls.Add(btnConfirm)
        Controls.Add(lblChangeItemName)
        Controls.Add(txtChangeItemName)
        Controls.Add(txtPriceBox)
        Controls.Add(lblPrice)
        Controls.Add(Label1)
        Controls.Add(lblItemName)
        Controls.Add(ComboBox1)
        Controls.Add(dgvMenuItems)
        Controls.Add(btnReturn)
        Name = "frmMenuItems"
        Text = "EDIT MENU ITEM"
        CType(dgvMenuItems, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnReturn As Button
    Friend WithEvents dgvMenuItems As DataGridView
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents lblItemName As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents txtPriceBox As TextBox
    Friend WithEvents txtChangeItemName As TextBox
    Friend WithEvents lblChangeItemName As Label
    Friend WithEvents btnConfirm As Button
    Friend WithEvents lblMenu As Label
End Class
