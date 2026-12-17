Public Class MainMenuForm
    Private Sub btnFarmer_Click(sender As Object, e As EventArgs) Handles btnFarmer.Click
        Dim f As New FarmerForm()
        f.ShowDialog()
    End Sub

    Private Sub btnCrop_Click(sender As Object, e As EventArgs) Handles btnCrop.Click
        Dim c As New CropForm()
        c.ShowDialog()
    End Sub

    Private Sub btnDistribution_Click(sender As Object, e As EventArgs) Handles btnDistribution.Click
        Dim d As New DistributionForm()
        d.ShowDialog()
    End Sub

End Class