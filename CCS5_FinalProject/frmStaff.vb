Imports MySql.Data.MySqlClient
Public Class frmStaff
    Dim MyConnection As MySqlConnection
    Dim restaurantDA As New MySqlDataAdapter
    Dim restaurantDS As New DataSet()
    Dim MyConnectionString As String = "datasource=localhost; username=root; password=; database=restaurant"
    Dim currentStaffID As Integer = 0

End Class