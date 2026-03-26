Imports MySql.Data.MySqlClient

Public Class frmOrders
    Dim MyConnection As MySqlConnection
    Dim restaurantDA As New MySqlDataAdapter
    Dim restaurantDS As New DataSet()
    Dim MyConnectionString As String = "datasource=localhost; username=root; password=; database=restaurant"
    Dim restaurantSQLQuery As String
    Dim currentSelectedItem As String = ""
    Dim currentAmount As Integer = 1
    Dim currentPrice As Decimal = 0
    Dim menuItems As New Dictionary(Of String, Decimal)

    ' Order and Customer variables
    Dim currentCustomerNo As Integer = 0
    Dim currentTableNo As Integer = 0
    Dim currentOrderID As Integer = 0
    Dim orderItems As New List(Of OrderItem)

    Private Class OrderItem
        Public itemName As String
        Public amount As Integer
        Public price As Decimal
        Public totalPrice As Decimal
    End Class

    Private Sub frmOrders_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GetNextCustomerNo()
        LoadVacantTables()
        LoadMenuPrices()
        UpdateMenuButtonTexts()
        EnableAllMenuButtons()
        txtAmount.Text = "1"
        UpdateTotalAmount()
    End Sub

    Private Sub GetNextCustomerNo()
        Try
            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()
                Dim query = "SELECT IFNULL(MAX(customerNo), 0) + 1 FROM customer"

                Using cmd As New MySqlCommand(query, MyConnection)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        currentCustomerNo = CInt(result)
                        txtCustomerNo.Text = currentCustomerNo.ToString()
                    End If
                End Using
            End Using
        Catch ex As MySqlException
            MsgBox("Error retrieving customer number: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadVacantTables()
        Try
            ComboBox1.Items.Clear()

            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()
                Dim query = "SELECT tableNo, capacity, tableStatus FROM restaur_table WHERE tableStatus = 'Vacant' ORDER BY tableNo"

                Using cmd As New MySqlCommand(query, MyConnection)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim tableNo = reader("tableNo").ToString()
                            Dim capacity = reader("capacity").ToString()
                            Dim displayText = "Table " & tableNo & " (Capacity: " & capacity & ")"
                            ComboBox1.Items.Add(displayText)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MsgBox("Error loading vacant tables: " & ex.Message)
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Try
            If ComboBox1.SelectedIndex <> -1 Then
                ' Extract table number from display text (e.g., "Table 1 (Capacity: 4)" -> "1")
                Dim displayText = ComboBox1.SelectedItem.ToString()
                Dim tableNoPart = displayText.Split(" ")(1)

                If Integer.TryParse(tableNoPart, currentTableNo) Then
                    ' Fetch and display table details in grid
                    Dim tableDetailsDS As New DataSet()
                    Using MyConnection As New MySqlConnection(MyConnectionString)
                        Dim query = "SELECT tableNo AS 'Table No', capacity AS 'Capacity', tableStatus AS 'Status' FROM restaur_table WHERE tableNo = @tableNo"
                        Dim da As New MySqlDataAdapter(query, MyConnection)
                        da.SelectCommand.Parameters.AddWithValue("@tableNo", currentTableNo)
                        da.Fill(tableDetailsDS, "tableDetails")
                    End Using

                    If tableDetailsDS.Tables.Contains("tableDetails") AndAlso tableDetailsDS.Tables("tableDetails").Rows.Count > 0 Then
                        dgvTableDetails.DataSource = tableDetailsDS.Tables("tableDetails")
                        dgvTableDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                    End If
                End If
            End If
        Catch ex As MySqlException
            MsgBox("Error selecting table: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadMenuPrices()
        Try
            menuItems.Clear()

            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()
                Dim query = "SELECT itemName, price FROM menu_item ORDER BY itemName"

                Using cmd As New MySqlCommand(query, MyConnection)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim itemName As String = reader("itemName").ToString()
                            Dim price As Decimal = CDec(reader("price"))
                            menuItems(itemName) = price
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MsgBox("Error loading menu items: " & ex.Message)
        End Try
    End Sub

    Private Function GetItemPrice(itemName As String) As Decimal
        If menuItems.ContainsKey(itemName) Then
            Return menuItems(itemName)
        Else
            MsgBox("Item not found in menu: " & itemName)
            Return 0D
        End If
    End Function

    Private Sub UpdateMenuButtonTexts()
        Try
            ' Dictionary mapping button control to menu item name
            Dim buttonItemMap As New Dictionary(Of Button, String) From {
                {btnCarbonara, "Carbonara"},
                {btnSpaghetti, "Spaghetti"},
                {btnMacNCheese, "Mac N' Cheese"},
                {btnFriedChicken, "Fried Chicken"},
                {btnBurgerSteak, "Burger Steak"},
                {btnFrenchFries, "French Fries"},
                {btnIceTea, "Ice Tea"},
                {btnSoda, "Soda"},
                {btnPineappleJuice, "Pineapple Juice"}
            }

            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()
                Dim query = "SELECT itemName FROM menu_item ORDER BY itemName"

                Using cmd As New MySqlCommand(query, MyConnection)
                    Using reader = cmd.ExecuteReader()
                        Dim currentItemIndex As Integer = 0
                        While reader.Read() AndAlso currentItemIndex < buttonItemMap.Count
                            Dim currentItemName As String = reader("itemName").ToString()
                            Dim buttonKey = buttonItemMap.Keys(currentItemIndex)
                            buttonKey.Text = currentItemName
                            currentItemIndex += 1
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MsgBox("Error updating menu button texts: " & ex.Message)
        End Try
    End Sub

    Private Sub EnableAllMenuButtons()
        btnCarbonara.Enabled = True
        btnSpaghetti.Enabled = True
        btnMacNCheese.Enabled = True
        btnFriedChicken.Enabled = True
        btnBurgerSteak.Enabled = True
        btnFrenchFries.Enabled = True
        btnIceTea.Enabled = True
        btnSoda.Enabled = True
        btnPineappleJuice.Enabled = True
    End Sub

    Private Sub DisableOtherButtons(excludeButton As Button)
        Dim allButtons As Button() = {btnCarbonara, btnSpaghetti, btnMacNCheese, btnFriedChicken,
                                       btnBurgerSteak, btnFrenchFries, btnIceTea, btnSoda, btnPineappleJuice}

        For Each btn In allButtons
            If btn IsNot excludeButton Then
                btn.Enabled = False
            End If
        Next
    End Sub

    Private Sub SelectMenuItem(itemName As String, price As Decimal, button As Button)
        currentSelectedItem = itemName
        currentPrice = price
        currentAmount = 1
        txtAmount.Text = "1"
        DisableOtherButtons(button)
        button.BackColor = Color.Khaki
    End Sub

    Private Sub DeselectMenuItem()
        currentSelectedItem = ""
        currentPrice = 0
        currentAmount = 1
        txtAmount.Text = "1"
        EnableAllMenuButtons()
        For Each ctrl In Me.Controls
            If TypeOf ctrl Is Button Then
                Dim btn = CType(ctrl, Button)
                If btn.Name.StartsWith("btn") AndAlso btn.Name <> "btnAdd" AndAlso
                   btn.Name <> "btnSubtract" AndAlso btn.Name <> "btnAddItem" AndAlso
                   btn.Name <> "btnReturn" AndAlso btn.Name <> "btnMainMenu" AndAlso
                   btn.Name <> "btnConfirmOrder" AndAlso btn.Name <> "btnClearAll" AndAlso
                   btn.Name <> "btnClearItem" Then
                    btn.BackColor = SystemColors.Control
                End If
            End If
        Next
    End Sub

    ' Menu Item Buttons
    Private Sub btnCarbonara_Click(sender As Object, e As EventArgs) Handles btnCarbonara.Click
        Dim itemName As String = btnCarbonara.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnCarbonara)
        End If
    End Sub

    Private Sub btnSpaghetti_Click(sender As Object, e As EventArgs) Handles btnSpaghetti.Click
        Dim itemName As String = btnSpaghetti.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnSpaghetti)
        End If
    End Sub

    Private Sub btnMacNCheese_Click(sender As Object, e As EventArgs) Handles btnMacNCheese.Click
        Dim itemName As String = btnMacNCheese.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnMacNCheese)
        End If
    End Sub

    Private Sub btnFriedChicken_Click(sender As Object, e As EventArgs) Handles btnFriedChicken.Click
        Dim itemName As String = btnFriedChicken.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnFriedChicken)
        End If
    End Sub

    Private Sub btnBurgerSteak_Click(sender As Object, e As EventArgs) Handles btnBurgerSteak.Click
        Dim itemName As String = btnBurgerSteak.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnBurgerSteak)
        End If
    End Sub

    Private Sub btnFrenchFries_Click(sender As Object, e As EventArgs) Handles btnFrenchFries.Click
        Dim itemName As String = btnFrenchFries.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnFrenchFries)
        End If
    End Sub

    Private Sub btnIceTea_Click(sender As Object, e As EventArgs) Handles btnIceTea.Click
        Dim itemName As String = btnIceTea.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnIceTea)
        End If
    End Sub

    Private Sub btnSoda_Click(sender As Object, e As EventArgs) Handles btnSoda.Click
        Dim itemName As String = btnSoda.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnSoda)
        End If
    End Sub

    Private Sub btnPineappleJuice_Click(sender As Object, e As EventArgs) Handles btnPineappleJuice.Click
        Dim itemName As String = btnPineappleJuice.Text
        If currentSelectedItem = itemName Then
            DeselectMenuItem()
        Else
            SelectMenuItem(itemName, GetItemPrice(itemName), btnPineappleJuice)
        End If
    End Sub

    ' Amount Controls
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If currentSelectedItem <> "" Then
            currentAmount += 1
            txtAmount.Text = currentAmount.ToString()
        Else
            MsgBox("Please select an item first")
        End If
    End Sub

    Private Sub btnSubtract_Click(sender As Object, e As EventArgs) Handles btnSubtract.Click
        If currentSelectedItem <> "" Then
            If currentAmount > 1 Then
                currentAmount -= 1
                txtAmount.Text = currentAmount.ToString()
            Else
                MsgBox("Minimum amount is 1")
            End If
        Else
            MsgBox("Please select an item first")
        End If
    End Sub

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        If Integer.TryParse(txtAmount.Text, currentAmount) AndAlso txtAmount.Text <> "" Then
        End If
    End Sub

    ' Add Item to Order
    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        If currentSelectedItem = "" Then
            MsgBox("Please select an item first")
            Return
        End If

        Try
            Dim totalPrice As Decimal = currentAmount * currentPrice

            ' Add to order items list
            Dim newItem As New OrderItem With {
                .itemName = currentSelectedItem,
                .amount = currentAmount,
                .price = currentPrice,
                .totalPrice = totalPrice
            }
            orderItems.Add(newItem)

            ' Update grid display
            LoadOrderDisplay()
            MsgBox(currentSelectedItem & " (x" & currentAmount & ") added to order")
            DeselectMenuItem()
            UpdateTotalAmount()

        Catch ex As Exception
            MsgBox("Error adding item: " & ex.Message)
        End Try
    End Sub

    ' Load Order Display in Grid
    Private Sub LoadOrderDisplay()
        Try
            Dim orderDisplayDS As New DataSet()
            Dim dt As New DataTable("orders")

            dt.Columns.Add("Item Name")
            dt.Columns.Add("Amount")
            dt.Columns.Add("Price")
            dt.Columns.Add("Total Price")

            For Each item In orderItems
                dt.Rows.Add(item.itemName, item.amount, item.price.ToString("F2"), item.totalPrice.ToString("F2"))
            Next

            dgvInitialOrders.DataSource = dt
            dgvInitialOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

        Catch ex As Exception
            MsgBox("Error loading order display: " & ex.Message)
        End Try
    End Sub

    ' Clear Item from Order
    Private Sub btnClearItem_Click(sender As Object, e As EventArgs) Handles btnClearItem.Click
        If dgvInitialOrders.SelectedRows.Count = 0 Then
            MsgBox("Please select an item to remove from the order")
            Return
        End If

        Try
            Dim selectedRow As DataGridViewRow = dgvInitialOrders.SelectedRows(0)
            Dim itemName As String = selectedRow.Cells(0).Value.ToString()

            ' Remove from list
            orderItems.RemoveAll(Function(x) x.itemName = itemName)

            LoadOrderDisplay()
            MsgBox("Item removed from order")
            UpdateTotalAmount()

        Catch ex As Exception
            MsgBox("Error removing item: " & ex.Message)
        End Try
    End Sub

    ' Clear All Items from Order
    Private Sub btnClearAll_Click(sender As Object, e As EventArgs) Handles btnClearAll.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to clear all items from the order?", "Confirm Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            orderItems.Clear()
            LoadOrderDisplay()
            MsgBox("All items cleared from order")
            UpdateTotalAmount()
        End If
    End Sub

    ' Confirm Order
    Private Sub btnConfirmOrder_Click(sender As Object, e As EventArgs) Handles btnConfirmOrder.Click
        If orderItems.Count = 0 Then
            MsgBox("Please add items to your order before confirming")
            Return
        End If

        If currentTableNo = 0 Then
            MsgBox("Please select a table")
            Return
        End If

        Try
            Dim totalAmount As Decimal = CalculateTotalAmount()
            Dim orderDateTime As DateTime = DateTime.Now
            Dim staffID As String = "STF02"
            Dim orderStatus As String = "Preparing"

            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()

                ' Insert into orders table
                Dim orderQuery = "INSERT INTO orders (customerNo, tableNo, staffID, orderStatus, orderDateTime, totalAmount) VALUES (@customerNo, @tableNo, @staffID, @orderStatus, @orderDateTime, @totalAmount)"

                Dim orderID As Integer = 0
                Using cmd As New MySqlCommand(orderQuery, MyConnection)
                    cmd.Parameters.AddWithValue("@customerNo", currentCustomerNo)
                    cmd.Parameters.AddWithValue("@tableNo", currentTableNo)
                    cmd.Parameters.AddWithValue("@staffID", staffID)
                    cmd.Parameters.AddWithValue("@orderStatus", orderStatus)
                    cmd.Parameters.AddWithValue("@orderDateTime", orderDateTime)
                    cmd.Parameters.AddWithValue("@totalAmount", totalAmount)
                    cmd.ExecuteNonQuery()

                    ' Get the inserted orderID
                    Using cmd2 As New MySqlCommand("SELECT LAST_INSERT_ID()", MyConnection)
                        orderID = CInt(cmd2.ExecuteScalar())
                    End Using
                End Using

                ' Insert order items into a details table (if you have one)
                ' For now, we'll insert each item
                For Each item In orderItems
                    Dim itemQuery = "INSERT INTO order_items (orderID, itemName, amount, price, totalPrice) VALUES (@orderID, @itemName, @amount, @price, @totalPrice)"
                    Using cmd As New MySqlCommand(itemQuery, MyConnection)
                        cmd.Parameters.AddWithValue("@orderID", orderID)
                        cmd.Parameters.AddWithValue("@itemName", item.itemName)
                        cmd.Parameters.AddWithValue("@amount", item.amount)
                        cmd.Parameters.AddWithValue("@price", item.price)
                        cmd.Parameters.AddWithValue("@totalPrice", item.totalPrice)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' Update table status to occupied
                Dim updateTableQuery = "UPDATE restaur_table SET tableStatus = 'Occupied' WHERE tableNo = @tableNo"
                Using cmd As New MySqlCommand(updateTableQuery, MyConnection)
                    cmd.Parameters.AddWithValue("@tableNo", currentTableNo)
                    cmd.ExecuteNonQuery()
                End Using

                ' Insert customer record
                Dim customerQuery = "INSERT INTO customer (customerNo) VALUES (@customerNo)"
                Using cmd As New MySqlCommand(customerQuery, MyConnection)
                    cmd.Parameters.AddWithValue("@customerNo", currentCustomerNo)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Order confirmed! Order ID: " & orderID & vbCrLf & "Total Amount: $" & totalAmount.ToString("F2"))

            ' Reset form
            orderItems.Clear()
            LoadOrderDisplay()
            GetNextCustomerNo()
            LoadVacantTables()
            ComboBox1.SelectedIndex = -1
            DeselectMenuItem()
            UpdateTotalAmount()

        Catch ex As MySqlException
            MsgBox("Error confirming order: " & ex.Message)
        End Try
    End Sub

    ' Calculate Total Amount
    Private Function CalculateTotalAmount() As Decimal
        Dim total As Decimal = 0
        For Each item In orderItems
            total += item.totalPrice
        Next
        Return total
    End Function

    ' Update Total Amount Display
    Private Sub UpdateTotalAmount()
        Dim total As Decimal = CalculateTotalAmount()
        txtTotalAmount.Text = total.ToString("F2")
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        frmMainMenu.Show()
        Me.Close()
    End Sub

    Private Sub btnMainMenu_Click(sender As Object, e As EventArgs) Handles btnMainMenu.Click
        frmMainMenu.Show()
        Me.Close()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs)
    End Sub
End Class
