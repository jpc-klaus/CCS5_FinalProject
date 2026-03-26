<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmKitchen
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
        dgvCurrentOrders = New DataGridView()
        lblCurrentOrders = New Label()
        btnConfirm = New Button()
        lblSelect = New Label()
        cbSelectOrder = New ComboBox()
        lblChangeItemName = New Label()
        btnPreparing = New Button()
        btnReady = New Button()
        btnDeleteOrder = New Button()
        btnOrderFinished = New Button()
        CType(dgvCurrentOrders, ComponentModel.ISupportInitialize).BeginInit()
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
        ' dgvCurrentOrders
        ' 
        dgvCurrentOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvCurrentOrders.Location = New Point(264, 72)
        dgvCurrentOrders.Name = "dgvCurrentOrders"
        dgvCurrentOrders.Size = New Size(422, 455)
        dgvCurrentOrders.TabIndex = 3
        ' 
        ' lblCurrentOrders
        ' 
        lblCurrentOrders.Location = New Point(264, 36)
        lblCurrentOrders.Name = "lblCurrentOrders"
        lblCurrentOrders.Size = New Size(422, 15)
        lblCurrentOrders.TabIndex = 4
        lblCurrentOrders.Text = "CURRENT ORDERS"
        lblCurrentOrders.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Location = New Point(37, 394)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(167, 63)
        btnConfirm.TabIndex = 6
        btnConfirm.Text = "CONFIRM"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' lblSelect
        ' 
        lblSelect.AutoSize = True
        lblSelect.Location = New Point(12, 99)
        lblSelect.Name = "lblSelect"
        lblSelect.Size = New Size(121, 15)
        lblSelect.TabIndex = 8
        lblSelect.Text = "Select Order Number:"
        ' 
        ' cbSelectOrder
        ' 
        cbSelectOrder.FormattingEnabled = True
        cbSelectOrder.Location = New Point(12, 117)
        cbSelectOrder.Name = "cbSelectOrder"
        cbSelectOrder.Size = New Size(134, 23)
        cbSelectOrder.TabIndex = 7
        ' 
        ' lblChangeItemName
        ' 
        lblChangeItemName.AutoSize = True
        lblChangeItemName.Location = New Point(12, 177)
        lblChangeItemName.Name = "lblChangeItemName"
        lblChangeItemName.Size = New Size(116, 15)
        lblChangeItemName.TabIndex = 12
        lblChangeItemName.Text = "Update Order Status:"
        ' 
        ' btnPreparing
        ' 
        btnPreparing.Location = New Point(12, 209)
        btnPreparing.Name = "btnPreparing"
        btnPreparing.Size = New Size(98, 63)
        btnPreparing.TabIndex = 13
        btnPreparing.Text = "PREPARING"
        btnPreparing.UseVisualStyleBackColor = True
        ' 
        ' btnReady
        ' 
        btnReady.Location = New Point(135, 209)
        btnReady.Name = "btnReady"
        btnReady.Size = New Size(98, 63)
        btnReady.TabIndex = 14
        btnReady.Text = "READY"
        btnReady.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteOrder
        ' 
        btnDeleteOrder.Location = New Point(12, 292)
        btnDeleteOrder.Name = "btnDeleteOrder"
        btnDeleteOrder.Size = New Size(98, 63)
        btnDeleteOrder.TabIndex = 15
        btnDeleteOrder.Text = "DELETE ORDER"
        btnDeleteOrder.UseVisualStyleBackColor = True
        ' 
        ' btnOrderFinished
        ' 
        btnOrderFinished.Location = New Point(135, 292)
        btnOrderFinished.Name = "btnOrderFinished"
        btnOrderFinished.Size = New Size(98, 63)
        btnOrderFinished.TabIndex = 16
        btnOrderFinished.Text = "ORDER FINISHED"
        btnOrderFinished.UseVisualStyleBackColor = True
        ' 
        ' frmKitchen
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(713, 634)
        Controls.Add(btnOrderFinished)
        Controls.Add(btnDeleteOrder)
        Controls.Add(btnReady)
        Controls.Add(btnPreparing)
        Controls.Add(lblChangeItemName)
        Controls.Add(lblSelect)
        Controls.Add(cbSelectOrder)
        Controls.Add(btnConfirm)
        Controls.Add(lblCurrentOrders)
        Controls.Add(dgvCurrentOrders)
        Controls.Add(btnReturn)
        Name = "frmKitchen"
        Text = "KITCHEN QUEUE"
        CType(dgvCurrentOrders, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnReturn As Button
    Friend WithEvents dgvCurrentOrders As DataGridView
    Friend WithEvents lblCurrentOrders As Label
    Friend WithEvents btnConfirm As Button
    Friend WithEvents lblSelect As Label
    Friend WithEvents cbSelectOrder As ComboBox
    Friend WithEvents lblChangeItemName As Label
    Friend WithEvents btnPreparing As Button
    Friend WithEvents btnReady As Button
    Friend WithEvents btnDeleteOrder As Button
    Friend WithEvents btnOrderFinished As Button
End Class
