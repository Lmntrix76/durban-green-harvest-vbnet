Imports System.Data.OleDb

Public Class CropForm
    Private db As New DatabaseHelper()

    Private Sub CropForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Manage Crops"
        LoadCrops()
    End Sub

    Private Sub LoadCrops()
        dgvCrops.DataSource = db.GetData("SELECT CropID, CropName, PlantingDate, HarvestDate, Quantity, FarmerID FROM Crop")
        dgvCrops.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim query As String = "INSERT INTO Crop (CropName, PlantingDate, HarvestDate, Quantity, FarmerID) VALUES (?, ?, ?, ?, ?)"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Name", txtName.Text),
            New OleDbParameter("@PlantingDate", dtpPlanting.Value),
            New OleDbParameter("@HarvestDate", dtpHarvest.Value),
            New OleDbParameter("@Quantity", CInt(txtQuantity.Text)),
            New OleDbParameter("@FarmerID", CInt(txtFarmerID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadCrops()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim query As String = "UPDATE Crop SET CropName=?, PlantingDate=?, HarvestDate=?, Quantity=?, FarmerID=? WHERE CropID=?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Name", txtName.Text),
            New OleDbParameter("@PlantingDate", dtpPlanting.Value),
            New OleDbParameter("@HarvestDate", dtpHarvest.Value),
            New OleDbParameter("@Quantity", CInt(txtQuantity.Text)),
            New OleDbParameter("@FarmerID", CInt(txtFarmerID.Text)),
            New OleDbParameter("@ID", CInt(txtID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadCrops()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim query As String = "DELETE FROM Crop WHERE CropID=?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@ID", CInt(txtID.Text))
        }
        If db.ExecuteNonQuery(query, parameters) Then LoadCrops()
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim query As String = "SELECT * FROM Crop WHERE CropName LIKE ?"
        Dim parameters As New List(Of OleDbParameter) From {
            New OleDbParameter("@Name", "%" & txtFilter.Text & "%")
        }
        dgvCrops.DataSource = db.GetData(query, parameters)
    End Sub
End Class
