Imports System.Data.OleDb

Public Class DistributionForm
    Private db As New DatabaseHelper()

    Private Sub DistributionForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Manage Distributions"
        LoadDistributions()
    End Sub

    Private Sub LoadDistributions()
        dgvDistributions.DataSource = db.GetData("SELECT DistributionID, Destination, DeliveryDate, QuantityDelivered, CropID FROM Distribution")
        dgvDistributions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim query As String = "INSERT INTO Distribution (Destination, DeliveryDate, QuantityDelivered, CropID) VALUES (?, ?, ?, ?)"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Destination", txtDestination.Text),
            New OleDbParameter("@DeliveryDate", dtpDelivery.Value),
            New OleDbParameter("@QuantityDelivered", CInt(txtQuantity.Text)),
            New OleDbParameter("@CropID", CInt(txtCropID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadDistributions()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim query As String = "UPDATE Distribution SET Destination=?, DeliveryDate=?, QuantityDelivered=?, CropID=? WHERE DistributionID=?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Destination", txtDestination.Text),
            New OleDbParameter("@DeliveryDate", dtpDelivery.Value),
            New OleDbParameter("@QuantityDelivered", CInt(txtQuantity.Text)),
            New OleDbParameter("@CropID", CInt(txtCropID.Text)),
            New OleDbParameter("@ID", CInt(txtID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadDistributions()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim query As String = "DELETE FROM Distribution WHERE DistributionID=?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@ID", CInt(txtID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadDistributions()
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim query As String = "SELECT * FROM Distribution WHERE Destination LIKE ?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Destination", "%" & txtFilter.Text & "%")
        }
        dgvDistributions.DataSource = db.GetData(query, parameters)
    End Sub
End Class
