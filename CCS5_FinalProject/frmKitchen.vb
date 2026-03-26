Imports MySql.Data.MySqlClient
Public Class frmKitchen
    Dim MyConnection As MySqlConnection
    Dim restaurantDA As New MySqlDataAdapter
    Dim restaurantDS As New DataSet()
    Dim MyConnectionString As String = "datasource=localhost; username=root; password=; database=restaurant"
    Dim currentOrderID As Integer = 0

    Private Sub frmKitchen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadOrders()
        PopulateOrderDropdown()
    End Sub

    Private Sub LoadOrders()
        Try
            restaurantDS.Clear()
            ' Load only orders with Preparing or Ready status
            Dim query = "SELECT orderID, customerNo, staffID, tableNo, orderStatus, orderDateTime, totalAmount " &
                       "FROM orders " &
                       "WHERE orderStatus IN ('Preparing', 'Ready') " &
                       "ORDER BY orderDateTime DESC"

            Using MyConnection As New MySqlConnection(MyConnectionString)
                restaurantDA.SelectCommand = New MySqlCommand(query, MyConnection)
                restaurantDA.Fill(restaurantDS, "orders")
            End Using

            If restaurantDS.Tables.Contains("orders") Then
                dgvCurrentOrders.DataSource = restaurantDS.Tables("orders")
                dgvCurrentOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

                ' Set column headers
                If dgvCurrentOrders.Columns.Count >= 7 Then
                    dgvCurrentOrders.Columns(0).HeaderText = "Order ID"
                    dgvCurrentOrders.Columns(1).HeaderText = "Customer No"
                    dgvCurrentOrders.Columns(2).HeaderText = "Staff ID"
                    dgvCurrentOrders.Columns(3).HeaderText = "Table No"
                    dgvCurrentOrders.Columns(4).HeaderText = "Order Status"
                    dgvCurrentOrders.Columns(5).HeaderText = "Order Date"
                    dgvCurrentOrders.Columns(6).HeaderText = "Total Amount"
                End If
            End If
        Catch ex As MySqlException
            MsgBox("Error loading orders: " & ex.Message)
        End Try
    End Sub

    Private Sub PopulateOrderDropdown()
        Try
            cbSelectOrder.Items.Clear()

            If restaurantDS.Tables.Contains("orders") Then
                For Each row In restaurantDS.Tables("orders").Rows
                    Dim orderID = row("orderID")
                    Dim customerNo = row("customerNo")
                    Dim tableNo = row("tableNo")
                    Dim displayText = "Order " & orderID & " - Table " & tableNo & " (Customer: " & customerNo & ")"
                    cbSelectOrder.Items.Add(displayText)
                Next
            End If
        Catch ex As Exception
            MsgBox("Error populating order dropdown: " & ex.Message)
        End Try
    End Sub

    Private Sub cbSelectOrder_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbSelectOrder.SelectedIndexChanged
        Try
            If cbSelectOrder.SelectedIndex <> -1 Then
                Dim selectedText = cbSelectOrder.SelectedItem.ToString()
                ' Extract order ID from display text (e.g., "Order 1 - Table 5..." -> "1")
                Dim orderIDPart = selectedText.Split(" ")(1)

                If Integer.TryParse(orderIDPart, currentOrderID) Then
                    ' Order selected, ready for status update
                End If
            End If
        Catch ex As Exception
            MsgBox("Error selecting order: " & ex.Message)
        End Try
    End Sub

    Private Sub btnPreparing_Click(sender As Object, e As EventArgs) Handles btnPreparing.Click
        If currentOrderID = 0 Then
            MsgBox("Please select an order first")
            Return
        End If

        UpdateOrderStatus(currentOrderID, "Preparing")
    End Sub

    Private Sub btnReady_Click(sender As Object, e As EventArgs) Handles btnReady.Click
        If currentOrderID = 0 Then
            MsgBox("Please select an order first")
            Return
        End If

        UpdateOrderStatus(currentOrderID, "Ready")
    End Sub

    Private Sub UpdateOrderStatus(orderID As Integer, newStatus As String)
        Try
            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()
                Dim query = "UPDATE orders SET orderStatus = @status WHERE orderID = @orderID"

                Using cmd As New MySqlCommand(query, MyConnection)
                    cmd.Parameters.AddWithValue("@status", newStatus)
                    cmd.Parameters.AddWithValue("@orderID", orderID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Order status updated to: " & newStatus)
            LoadOrders()
            PopulateOrderDropdown()
            cbSelectOrder.SelectedIndex = -1
            currentOrderID = 0
        Catch ex As MySqlException
            MsgBox("Error updating order status: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDeleteOrder_Click(sender As Object, e As EventArgs) Handles btnDeleteOrder.Click
        If currentOrderID = 0 Then
            MsgBox("Please select an order first")
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this order?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Try
                Using MyConnection As New MySqlConnection(MyConnectionString)
                    MyConnection.Open()

                    ' Delete order items first (foreign key constraint)
                    Dim deleteItemsQuery = "DELETE FROM order_items WHERE orderID = @orderID"
                    Using cmd As New MySqlCommand(deleteItemsQuery, MyConnection)
                        cmd.Parameters.AddWithValue("@orderID", currentOrderID)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Delete order
                    Dim deleteOrderQuery = "DELETE FROM orders WHERE orderID = @orderID"
                    Using cmd As New MySqlCommand(deleteOrderQuery, MyConnection)
                        cmd.Parameters.AddWithValue("@orderID", currentOrderID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MsgBox("Order deleted successfully")
                LoadOrders()
                PopulateOrderDropdown()
                cbSelectOrder.SelectedIndex = -1
                currentOrderID = 0
            Catch ex As MySqlException
                MsgBox("Error deleting order: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnOrderFinished_Click(sender As Object, e As EventArgs) Handles btnOrderFinished.Click
        If currentOrderID = 0 Then
            MsgBox("Please select an order first")
            Return
        End If

        Try
            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()
                Dim query = "UPDATE orders SET orderStatus = @status WHERE orderID = @orderID"

                Using cmd As New MySqlCommand(query, MyConnection)
                    cmd.Parameters.AddWithValue("@status", "Finished")
                    cmd.Parameters.AddWithValue("@orderID", currentOrderID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Order marked as finished")
            LoadOrders()
            PopulateOrderDropdown()
            cbSelectOrder.SelectedIndex = -1
            currentOrderID = 0
        Catch ex As MySqlException
            MsgBox("Error marking order as finished: " & ex.Message)
        End Try
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        frmMainMenu.Show()
        Me.Close()
    End Sub

    Private Sub dgvCurrentOrders_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCurrentOrders.CellContentClick

    End Sub
End Class