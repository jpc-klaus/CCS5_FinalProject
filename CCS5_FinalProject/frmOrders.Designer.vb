<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOrders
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
        dgvInitialOrders = New DataGridView()
        lblOrder = New Label()
        btnCarbonara = New Button()
        btnSpaghetti = New Button()
        btnMacNCheese = New Button()
        btnConfirmOrder = New Button()
        btnSubtract = New Button()
        btnClearAll = New Button()
        btnAdd = New Button()
        btnFriedChicken = New Button()
        btnBurgerSteak = New Button()
        btnFrenchFries = New Button()
        txtAmount = New TextBox()
        gbPasta = New GroupBox()
        gbFastFood = New GroupBox()
        gbDrinks = New GroupBox()
        btnIceTea = New Button()
        btnSoda = New Button()
        btnPineappleJuice = New Button()
        txtTotalAmount = New TextBox()
        lblTotalAmount = New Label()
        btnClearItem = New Button()
        btnAddItem = New Button()
        lblOrderID = New Label()
        lblTableNo = New Label()
        cbSelectTable = New ComboBox()
        txtOrderID = New TextBox()
        dgvTableDetails = New DataGridView()
        lblTable = New Label()
        lblStaffID = New Label()
        lblCustomer = New Label()
        txtStaffID = New TextBox()
        txtCustomer = New TextBox()
        lblDate = New Label()
        dtOrderDateTime = New DateTimePicker()
        CType(dgvInitialOrders, ComponentModel.ISupportInitialize).BeginInit()
        gbPasta.SuspendLayout()
        gbFastFood.SuspendLayout()
        gbDrinks.SuspendLayout()
        CType(dgvTableDetails, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnReturn
        ' 
        btnReturn.Location = New Point(12, 12)
        btnReturn.Name = "btnReturn"
        btnReturn.Size = New Size(73, 63)
        btnReturn.TabIndex = 1
        btnReturn.Text = "Return"
        btnReturn.UseVisualStyleBackColor = True
        ' 
        ' dgvInitialOrders
        ' 
        dgvInitialOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvInitialOrders.Location = New Point(688, 232)
        dgvInitialOrders.Name = "dgvInitialOrders"
        dgvInitialOrders.Size = New Size(380, 394)
        dgvInitialOrders.TabIndex = 2
        ' 
        ' lblOrder
        ' 
        lblOrder.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        lblOrder.Location = New Point(688, 205)
        lblOrder.Name = "lblOrder"
        lblOrder.Size = New Size(380, 23)
        lblOrder.TabIndex = 3
        lblOrder.Text = "ORDER TAB"
        lblOrder.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnCarbonara
        ' 
        btnCarbonara.Location = New Point(28, 26)
        btnCarbonara.Name = "btnCarbonara"
        btnCarbonara.Size = New Size(109, 103)
        btnCarbonara.TabIndex = 4
        btnCarbonara.Text = "Carbonara"
        btnCarbonara.UseVisualStyleBackColor = True
        ' 
        ' btnSpaghetti
        ' 
        btnSpaghetti.Location = New Point(168, 26)
        btnSpaghetti.Name = "btnSpaghetti"
        btnSpaghetti.Size = New Size(109, 103)
        btnSpaghetti.TabIndex = 5
        btnSpaghetti.Text = "Spaghetti"
        btnSpaghetti.UseVisualStyleBackColor = True
        ' 
        ' btnMacNCheese
        ' 
        btnMacNCheese.Location = New Point(306, 26)
        btnMacNCheese.Name = "btnMacNCheese"
        btnMacNCheese.Size = New Size(109, 103)
        btnMacNCheese.TabIndex = 6
        btnMacNCheese.Text = "Mac N' Cheese"
        btnMacNCheese.UseVisualStyleBackColor = True
        ' 
        ' btnConfirmOrder
        ' 
        btnConfirmOrder.Location = New Point(596, 546)
        btnConfirmOrder.Name = "btnConfirmOrder"
        btnConfirmOrder.Size = New Size(73, 63)
        btnConfirmOrder.TabIndex = 8
        btnConfirmOrder.Text = "CONFIRM ORDER"
        btnConfirmOrder.UseVisualStyleBackColor = True
        ' 
        ' btnSubtract
        ' 
        btnSubtract.Location = New Point(478, 330)
        btnSubtract.Name = "btnSubtract"
        btnSubtract.Size = New Size(73, 63)
        btnSubtract.TabIndex = 9
        btnSubtract.Text = "SUBTRACT AMOUNT"
        btnSubtract.UseVisualStyleBackColor = True
        ' 
        ' btnClearAll
        ' 
        btnClearAll.Location = New Point(596, 464)
        btnClearAll.Name = "btnClearAll"
        btnClearAll.Size = New Size(73, 63)
        btnClearAll.TabIndex = 10
        btnClearAll.Text = "CLEAR ORDER"
        btnClearAll.UseVisualStyleBackColor = True
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(478, 232)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(73, 63)
        btnAdd.TabIndex = 11
        btnAdd.Text = "ADD AMOUNT"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnFriedChicken
        ' 
        btnFriedChicken.Location = New Point(28, 25)
        btnFriedChicken.Name = "btnFriedChicken"
        btnFriedChicken.Size = New Size(109, 103)
        btnFriedChicken.TabIndex = 12
        btnFriedChicken.Text = "Fried Chicken"
        btnFriedChicken.UseVisualStyleBackColor = True
        ' 
        ' btnBurgerSteak
        ' 
        btnBurgerSteak.Location = New Point(168, 25)
        btnBurgerSteak.Name = "btnBurgerSteak"
        btnBurgerSteak.Size = New Size(109, 103)
        btnBurgerSteak.TabIndex = 13
        btnBurgerSteak.Text = "Burger Steak"
        btnBurgerSteak.UseVisualStyleBackColor = True
        ' 
        ' btnFrenchFries
        ' 
        btnFrenchFries.Location = New Point(306, 25)
        btnFrenchFries.Name = "btnFrenchFries"
        btnFrenchFries.Size = New Size(109, 103)
        btnFrenchFries.TabIndex = 14
        btnFrenchFries.Text = "French Fries"
        btnFrenchFries.UseVisualStyleBackColor = True
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(487, 301)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(54, 23)
        txtAmount.TabIndex = 17
        txtAmount.TextAlign = HorizontalAlignment.Center
        ' 
        ' gbPasta
        ' 
        gbPasta.Controls.Add(btnCarbonara)
        gbPasta.Controls.Add(btnSpaghetti)
        gbPasta.Controls.Add(btnMacNCheese)
        gbPasta.Location = New Point(12, 179)
        gbPasta.Name = "gbPasta"
        gbPasta.Size = New Size(447, 145)
        gbPasta.TabIndex = 18
        gbPasta.TabStop = False
        gbPasta.Text = "PASTA"
        ' 
        ' gbFastFood
        ' 
        gbFastFood.Controls.Add(btnFriedChicken)
        gbFastFood.Controls.Add(btnBurgerSteak)
        gbFastFood.Controls.Add(btnFrenchFries)
        gbFastFood.Location = New Point(12, 330)
        gbFastFood.Name = "gbFastFood"
        gbFastFood.Size = New Size(447, 145)
        gbFastFood.TabIndex = 19
        gbFastFood.TabStop = False
        gbFastFood.Text = "FAST FOOD"
        ' 
        ' gbDrinks
        ' 
        gbDrinks.Controls.Add(btnIceTea)
        gbDrinks.Controls.Add(btnSoda)
        gbDrinks.Controls.Add(btnPineappleJuice)
        gbDrinks.Location = New Point(12, 481)
        gbDrinks.Name = "gbDrinks"
        gbDrinks.Size = New Size(447, 145)
        gbDrinks.TabIndex = 20
        gbDrinks.TabStop = False
        gbDrinks.Text = "DRINKS"
        ' 
        ' btnIceTea
        ' 
        btnIceTea.Location = New Point(28, 25)
        btnIceTea.Name = "btnIceTea"
        btnIceTea.Size = New Size(109, 103)
        btnIceTea.TabIndex = 12
        btnIceTea.Text = "Ice Tea"
        btnIceTea.UseVisualStyleBackColor = True
        ' 
        ' btnSoda
        ' 
        btnSoda.Location = New Point(168, 25)
        btnSoda.Name = "btnSoda"
        btnSoda.Size = New Size(109, 103)
        btnSoda.TabIndex = 13
        btnSoda.Text = "Soda"
        btnSoda.UseVisualStyleBackColor = True
        ' 
        ' btnPineappleJuice
        ' 
        btnPineappleJuice.Location = New Point(306, 25)
        btnPineappleJuice.Name = "btnPineappleJuice"
        btnPineappleJuice.Size = New Size(109, 103)
        btnPineappleJuice.TabIndex = 14
        btnPineappleJuice.Text = "Pineapple Juice"
        btnPineappleJuice.UseVisualStyleBackColor = True
        ' 
        ' txtTotalAmount
        ' 
        txtTotalAmount.Location = New Point(478, 567)
        txtTotalAmount.Name = "txtTotalAmount"
        txtTotalAmount.Size = New Size(102, 23)
        txtTotalAmount.TabIndex = 21
        ' 
        ' lblTotalAmount
        ' 
        lblTotalAmount.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        lblTotalAmount.Location = New Point(477, 546)
        lblTotalAmount.Name = "lblTotalAmount"
        lblTotalAmount.Size = New Size(113, 23)
        lblTotalAmount.TabIndex = 22
        lblTotalAmount.Text = "TOTAL AMOUNT:"
        lblTotalAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnClearItem
        ' 
        btnClearItem.Location = New Point(596, 330)
        btnClearItem.Name = "btnClearItem"
        btnClearItem.Size = New Size(73, 63)
        btnClearItem.TabIndex = 23
        btnClearItem.Text = "CLEAR ITEM"
        btnClearItem.UseVisualStyleBackColor = True
        ' 
        ' btnAddItem
        ' 
        btnAddItem.Location = New Point(596, 232)
        btnAddItem.Name = "btnAddItem"
        btnAddItem.Size = New Size(73, 63)
        btnAddItem.TabIndex = 24
        btnAddItem.Text = "ADD ITEM"
        btnAddItem.UseVisualStyleBackColor = True
        ' 
        ' lblOrderID
        ' 
        lblOrderID.AutoSize = True
        lblOrderID.Location = New Point(12, 99)
        lblOrderID.Name = "lblOrderID"
        lblOrderID.Size = New Size(57, 15)
        lblOrderID.TabIndex = 25
        lblOrderID.Text = "Order ID: "
        ' 
        ' lblTableNo
        ' 
        lblTableNo.AutoSize = True
        lblTableNo.Location = New Point(12, 138)
        lblTableNo.Name = "lblTableNo"
        lblTableNo.Size = New Size(71, 15)
        lblTableNo.TabIndex = 26
        lblTableNo.Text = "Select Table:"
        ' 
        ' cbSelectTable
        ' 
        cbSelectTable.FormattingEnabled = True
        cbSelectTable.Location = New Point(89, 135)
        cbSelectTable.Name = "cbSelectTable"
        cbSelectTable.Size = New Size(85, 23)
        cbSelectTable.TabIndex = 27
        ' 
        ' txtOrderID
        ' 
        txtOrderID.Location = New Point(89, 99)
        txtOrderID.Name = "txtOrderID"
        txtOrderID.ReadOnly = True
        txtOrderID.Size = New Size(85, 23)
        txtOrderID.TabIndex = 28
        txtOrderID.TextAlign = HorizontalAlignment.Center
        ' 
        ' dgvTableDetails
        ' 
        dgvTableDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTableDetails.Location = New Point(688, 96)
        dgvTableDetails.Name = "dgvTableDetails"
        dgvTableDetails.Size = New Size(380, 98)
        dgvTableDetails.TabIndex = 29
        ' 
        ' lblTable
        ' 
        lblTable.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        lblTable.Location = New Point(688, 70)
        lblTable.Name = "lblTable"
        lblTable.Size = New Size(380, 23)
        lblTable.TabIndex = 30
        lblTable.Text = "TABLE DETAILS"
        lblTable.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblStaffID
        ' 
        lblStaffID.AutoSize = True
        lblStaffID.Location = New Point(223, 102)
        lblStaffID.Name = "lblStaffID"
        lblStaffID.Size = New Size(51, 15)
        lblStaffID.TabIndex = 31
        lblStaffID.Text = "Staff ID: "
        ' 
        ' lblCustomer
        ' 
        lblCustomer.AutoSize = True
        lblCustomer.Location = New Point(223, 143)
        lblCustomer.Name = "lblCustomer"
        lblCustomer.Size = New Size(112, 15)
        lblCustomer.TabIndex = 32
        lblCustomer.Text = "Customer Number: "
        ' 
        ' txtStaffID
        ' 
        txtStaffID.Location = New Point(280, 99)
        txtStaffID.Name = "txtStaffID"
        txtStaffID.ReadOnly = True
        txtStaffID.Size = New Size(85, 23)
        txtStaffID.TabIndex = 33
        txtStaffID.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtCustomer
        ' 
        txtCustomer.Location = New Point(332, 135)
        txtCustomer.Name = "txtCustomer"
        txtCustomer.ReadOnly = True
        txtCustomer.Size = New Size(85, 23)
        txtCustomer.TabIndex = 34
        txtCustomer.TextAlign = HorizontalAlignment.Center
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.Location = New Point(422, 104)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(37, 15)
        lblDate.TabIndex = 35
        lblDate.Text = "Date: "
        ' 
        ' dtOrderDateTime
        ' 
        dtOrderDateTime.Location = New Point(465, 99)
        dtOrderDateTime.Name = "dtOrderDateTime"
        dtOrderDateTime.Size = New Size(195, 23)
        dtOrderDateTime.TabIndex = 36
        ' 
        ' frmOrders
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1080, 638)
        Controls.Add(dtOrderDateTime)
        Controls.Add(lblDate)
        Controls.Add(txtCustomer)
        Controls.Add(txtStaffID)
        Controls.Add(lblCustomer)
        Controls.Add(lblStaffID)
        Controls.Add(lblTable)
        Controls.Add(dgvTableDetails)
        Controls.Add(txtOrderID)
        Controls.Add(cbSelectTable)
        Controls.Add(lblTableNo)
        Controls.Add(lblOrderID)
        Controls.Add(btnAddItem)
        Controls.Add(txtTotalAmount)
        Controls.Add(btnClearItem)
        Controls.Add(lblTotalAmount)
        Controls.Add(gbDrinks)
        Controls.Add(txtAmount)
        Controls.Add(btnAdd)
        Controls.Add(btnClearAll)
        Controls.Add(btnSubtract)
        Controls.Add(btnConfirmOrder)
        Controls.Add(lblOrder)
        Controls.Add(dgvInitialOrders)
        Controls.Add(btnReturn)
        Controls.Add(gbPasta)
        Controls.Add(gbFastFood)
        Name = "frmOrders"
        Text = "ORDERING"
        CType(dgvInitialOrders, ComponentModel.ISupportInitialize).EndInit()
        gbPasta.ResumeLayout(False)
        gbFastFood.ResumeLayout(False)
        gbDrinks.ResumeLayout(False)
        CType(dgvTableDetails, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnReturn As Button
    Friend WithEvents dgvInitialOrders As DataGridView
    Friend WithEvents lblOrder As Label
    Friend WithEvents btnCarbonara As Button
    Friend WithEvents btnSpaghetti As Button
    Friend WithEvents btnMacNCheese As Button
    Friend WithEvents btnConfirmOrder As Button
    Friend WithEvents btnSubtract As Button
    Friend WithEvents btnClearAll As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnFriedChicken As Button
    Friend WithEvents btnBurgerSteak As Button
    Friend WithEvents btnFrenchFries As Button
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents gbPasta As GroupBox
    Friend WithEvents gbFastFood As GroupBox
    Friend WithEvents gbDrinks As GroupBox
    Friend WithEvents btnIceTea As Button
    Friend WithEvents btnSoda As Button
    Friend WithEvents btnPineappleJuice As Button
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents btnClearItem As Button
    Friend WithEvents btnAddItem As Button
    Friend WithEvents lblOrderID As Label
    Friend WithEvents lblTableNo As Label
    Friend WithEvents cbSelectTable As ComboBox
    Friend WithEvents txtOrderID As TextBox
    Friend WithEvents dgvTableDetails As DataGridView
    Friend WithEvents lblTable As Label
    Friend WithEvents lblStaffID As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents txtStaffID As TextBox
    Friend WithEvents txtCustomer As TextBox
    Friend WithEvents lblDate As Label
    Friend WithEvents dtOrderDateTime As DateTimePicker
End Class
