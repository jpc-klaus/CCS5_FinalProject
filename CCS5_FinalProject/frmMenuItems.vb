Imports MySql.Data.MySqlClient

Public Class frmMenuItems
    Dim MyConnection As MySqlConnection
    Dim restaurantDA As New MySqlDataAdapter
    Dim restaurantDS As New DataSet()
    Dim MyConnectionString As String = "datasource=localhost; username=root; password=; database=restaurant"
    Dim restaurantSQLQuery As String
    Dim currentSelectedItem As String = ""
    Dim menuItems As New Dictionary(Of String, Decimal)
    Dim currentItemId As Integer = 0

    Private Sub frmEditMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMenuItems()
        PopulateComboBox()
        DisplayAllMenuItems()
    End Sub
    Private Sub LoadMenuItems()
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

    Private Sub PopulateComboBox()
        Try
            ComboBox1.Items.Clear()

            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()
                Dim query = "SELECT itemName FROM menu_item ORDER BY itemName"

                Using cmd As New MySqlCommand(query, MyConnection)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            ComboBox1.Items.Add(reader("itemName").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MsgBox("Error populating combo box: " & ex.Message)
        End Try
    End Sub

    Private Sub DisplayAllMenuItems()
        Try
            restaurantDS.Clear()
            restaurantSQLQuery = "SELECT itemID, itemName, price, category FROM menu_item ORDER BY itemName"

            Using MyConnection As New MySqlConnection(MyConnectionString)
                restaurantDA.SelectCommand = New MySqlCommand(restaurantSQLQuery, MyConnection)
                restaurantDA.Fill(restaurantDS, "menu")
            End Using

            If restaurantDS.Tables.Contains("menu") Then
                dgvMenuItems.DataSource = restaurantDS.Tables("menu")
                dgvMenuItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None

                If dgvMenuItems.Columns.Count >= 4 Then
                    dgvMenuItems.Columns(0).HeaderText = "Item ID"
                    dgvMenuItems.Columns(0).Width = 60

                    dgvMenuItems.Columns(1).HeaderText = "Item Name"
                    dgvMenuItems.Columns(1).Width = 150

                    dgvMenuItems.Columns(2).HeaderText = "Price"
                    dgvMenuItems.Columns(2).Width = 80

                    dgvMenuItems.Columns(3).HeaderText = "Category"
                    dgvMenuItems.Columns(3).Width = 120
                End If
            End If
        Catch ex As MySqlException
            MsgBox("Database error: " & ex.Message)
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Try
            If ComboBox1.SelectedIndex <> -1 Then
                currentSelectedItem = ComboBox1.SelectedItem.ToString()
                txtChangeItemName.Text = currentSelectedItem

                Using MyConnection As New MySqlConnection(MyConnectionString)
                    MyConnection.Open()
                    Dim query = "SELECT itemID, price FROM menu_item WHERE itemName = @itemName"

                    Using cmd As New MySqlCommand(query, MyConnection)
                        cmd.Parameters.AddWithValue("@itemName", currentSelectedItem)
                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then
                                currentItemId = CInt(reader("itemID"))
                                Dim price = CDec(reader("price"))
                                txtPriceBox.Text = price.ToString("F2")
                            End If
                        End Using
                    End Using
                End Using
            End If
        Catch ex As MySqlException
            MsgBox("Error selecting item: " & ex.Message)
        End Try
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If currentSelectedItem = "" Then
            MsgBox("Please select an item first")
            Return
        End If

        Try
            Dim newPrice As Decimal = 0
            Dim newItemName As String = txtChangeItemName.Text.Trim()

            If Not Decimal.TryParse(txtPriceBox.Text, newPrice) Then
                MsgBox("Please enter a valid price")
                Return
            End If

            If newPrice < 0 Then
                MsgBox("Price cannot be negative")
                Return
            End If

            Using MyConnection As New MySqlConnection(MyConnectionString)
                MyConnection.Open()

                Dim query = "UPDATE menu_item SET itemName = @itemName, price = @price WHERE itemID = @itemID"

                Using cmd As New MySqlCommand(query, MyConnection)
                    cmd.Parameters.AddWithValue("@itemID", currentItemId)
                    cmd.Parameters.AddWithValue("@itemName", newItemName)
                    cmd.Parameters.AddWithValue("@price", newPrice)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Menu item updated successfully")

            LoadMenuItems()
            PopulateComboBox()
            DisplayAllMenuItems()

            currentSelectedItem = ""
            currentItemId = 0
            txtChangeItemName.Text = ""
            txtPriceBox.Text = ""
            ComboBox1.SelectedIndex = -1

        Catch ex As MySqlException
            MsgBox("Error updating menu item: " & ex.Message)
        End Try
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        frmMainMenu.Show()
        Me.Close()
    End Sub

    Private Sub dgvMenuItems_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMenuItems.CellContentClick

    End Sub
End Class