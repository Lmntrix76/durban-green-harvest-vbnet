Imports System.Data.OleDb

Public Class FarmerForm
    Private db As New DatabaseHelper()

    Private Sub FarmerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFarmers()
    End Sub

    Private Sub LoadFarmers()
        dgvFarmers.DataSource = db.GetData("SELECT FarmerID, Name, Contact, AssignedCrop FROM Farmer")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim query As String = "INSERT INTO Farmer (Name, Contact, AssignedCrop) VALUES (?, ?, ?)"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Name", txtName.Text),
            New OleDbParameter("@Contact", txtContact.Text),
            New OleDbParameter("@Crop", txtCrop.Text)
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadFarmers()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim query As String = "UPDATE Farmer SET Name=?, Contact=?, AssignedCrop=? WHERE FarmerID=?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Name", txtName.Text),
            New OleDbParameter("@Contact", txtContact.Text),
            New OleDbParameter("@Crop", txtCrop.Text),
            New OleDbParameter("@ID", CInt(txtID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadFarmers()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim query As String = "DELETE FROM Farmer WHERE FarmerID=?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@ID", CInt(txtID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadFarmers()
    End Sub
End Class
