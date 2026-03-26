Public Class frmMainMenu
    Private Sub btnOrders_Click(sender As Object, e As EventArgs) Handles btnOrders.Click
        frmOrders.Show()
        Me.Hide()
    End Sub
    Private Sub btnKitchen_Click(sender As Object, e As EventArgs) Handles btnKitchen.Click
        frmKitchen.Show()
        Me.Hide()
    End Sub

    Private Sub btnStaff_Click(sender As Object, e As EventArgs) Handles btnStaff.Click
        frmStaff.Show()
        Me.Hide()
    End Sub

    Private Sub btnTransaction_Click(sender As Object, e As EventArgs) Handles btnTransaction.Click
        frmTransaction.Show()
        Me.Hide()
    End Sub
    Private Sub btMenuItem_Click(sender As Object, e As EventArgs) Handles btMenuItem.Click
        frmMenuItems.Show()
        Me.Hide()
    End Sub
    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        frmInventory.Show()
        Me.Hide()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmTables.Show()
        Me.Hide()
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
End Class
