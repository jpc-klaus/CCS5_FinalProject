Imports MySql.Data.MySqlClient
Public Class frmInventory
    Dim MyConnection As MySqlConnection
    Dim restaurantDA As New MySqlDataAdapter
    Dim restaurantDS As New DataSet()
    Dim MyConnectionString As String = "datasource=localhost; username=root; password=; database=restaurant"

    Private Sub frmInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadInventory()
    End Sub

    Private Sub LoadInventory()
        Try
            restaurantDS.Clear()
            ' Query to join ingredient table with supplier table
            Dim query = "SELECT i.ingredientID, i.supplierID, s.supplierName, i.ingredientName, i.quantityAvailable " &
                       "FROM ingredient i " &
                       "INNER JOIN supplier s ON i.supplierID = s.supplierID " &
                       "ORDER BY i.ingredientName"

            Using MyConnection As New MySqlConnection(MyConnectionString)
                restaurantDA.SelectCommand = New MySqlCommand(query, MyConnection)
                restaurantDA.Fill(restaurantDS, "inventory")
            End Using

            If restaurantDS.Tables.Contains("inventory") Then
                dgvInventory.DataSource = restaurantDS.Tables("inventory")
                dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

                ' Set column headers
                If dgvInventory.Columns.Count >= 5 Then
                    dgvInventory.Columns(0).HeaderText = "Ingredient ID"
                    dgvInventory.Columns(1).HeaderText = "Supplier ID"
                    dgvInventory.Columns(2).HeaderText = "Supplier Name"
                    dgvInventory.Columns(3).HeaderText = "Ingredient Name"
                    dgvInventory.Columns(4).HeaderText = "Quantity Available"
                End If
            End If
        Catch ex As MySqlException
            MsgBox("Error loading inventory: " & ex.Message)
        End Try
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        frmMainMenu.Show()
        Me.Close()
    End Sub
End Class