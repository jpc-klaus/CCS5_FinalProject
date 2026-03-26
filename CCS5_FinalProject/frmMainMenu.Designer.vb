<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMainMenu
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        btMenuItem = New Button()
        btnExit = New Button()
        btnOrders = New Button()
        btnStaff = New Button()
        btnKitchen = New Button()
        btnInventory = New Button()
        btnTransaction = New Button()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' btMenuItem
        ' 
        btMenuItem.BackColor = Color.IndianRed
        btMenuItem.Location = New Point(18, 276)
        btMenuItem.Name = "btMenuItem"
        btMenuItem.Size = New Size(180, 123)
        btMenuItem.TabIndex = 13
        btMenuItem.Text = "&MENU ITEMS"
        btMenuItem.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.IndianRed
        btnExit.Location = New Point(635, 276)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(180, 123)
        btnExit.TabIndex = 17
        btnExit.Text = "E&XIT"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnOrders
        ' 
        btnOrders.BackColor = Color.IndianRed
        btnOrders.Location = New Point(18, 130)
        btnOrders.Name = "btnOrders"
        btnOrders.Size = New Size(180, 123)
        btnOrders.TabIndex = 12
        btnOrders.Text = "&ADD ORDER"
        btnOrders.UseVisualStyleBackColor = False
        ' 
        ' btnStaff
        ' 
        btnStaff.BackColor = Color.IndianRed
        btnStaff.Location = New Point(432, 130)
        btnStaff.Name = "btnStaff"
        btnStaff.Size = New Size(180, 123)
        btnStaff.TabIndex = 16
        btnStaff.Text = "&STAFF"
        btnStaff.UseVisualStyleBackColor = False
        ' 
        ' btnKitchen
        ' 
        btnKitchen.BackColor = Color.IndianRed
        btnKitchen.Location = New Point(222, 130)
        btnKitchen.Name = "btnKitchen"
        btnKitchen.Size = New Size(180, 123)
        btnKitchen.TabIndex = 15
        btnKitchen.Text = "&KITCHEN QUEUE"
        btnKitchen.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.IndianRed
        btnInventory.Location = New Point(222, 276)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(180, 123)
        btnInventory.TabIndex = 18
        btnInventory.Text = "&INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' btnTransaction
        ' 
        btnTransaction.BackColor = Color.IndianRed
        btnTransaction.Location = New Point(635, 130)
        btnTransaction.Name = "btnTransaction"
        btnTransaction.Size = New Size(180, 123)
        btnTransaction.TabIndex = 20
        btnTransaction.Text = "&TRANSACTION"
        btnTransaction.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.IndianRed
        Button1.Location = New Point(432, 276)
        Button1.Name = "Button1"
        Button1.Size = New Size(180, 123)
        Button1.TabIndex = 21
        Button1.Text = "&EDIT TABLES"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' frmMainMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(843, 517)
        Controls.Add(Button1)
        Controls.Add(btnTransaction)
        Controls.Add(btnInventory)
        Controls.Add(btMenuItem)
        Controls.Add(btnExit)
        Controls.Add(btnOrders)
        Controls.Add(btnStaff)
        Controls.Add(btnKitchen)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmMainMenu"
        Text = "PASTA LA BISTA MANAGEMENT"
        ResumeLayout(False)
    End Sub
    Friend WithEvents btMenuItem As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnOrders As Button
    Friend WithEvents btnStaff As Button
    Friend WithEvents btnKitchen As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnTransaction As Button
    Friend WithEvents Button1 As Button

End Class
