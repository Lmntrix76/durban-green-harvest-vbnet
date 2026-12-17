<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainMenuForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnFarmer = New System.Windows.Forms.Button()
        Me.btnCrop = New System.Windows.Forms.Button()
        Me.btnDistribution = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnFarmer
        '
        Me.btnFarmer.Location = New System.Drawing.Point(74, 144)
        Me.btnFarmer.Name = "btnFarmer"
        Me.btnFarmer.Size = New System.Drawing.Size(119, 53)
        Me.btnFarmer.TabIndex = 0
        Me.btnFarmer.Text = "FarmerForm"
        Me.btnFarmer.UseVisualStyleBackColor = True
        '
        'btnCrop
        '
        Me.btnCrop.Location = New System.Drawing.Point(331, 145)
        Me.btnCrop.Name = "btnCrop"
        Me.btnCrop.Size = New System.Drawing.Size(124, 52)
        Me.btnCrop.TabIndex = 1
        Me.btnCrop.Text = "CropForm"
        Me.btnCrop.UseVisualStyleBackColor = True
        '
        'btnDistribution
        '
        Me.btnDistribution.Location = New System.Drawing.Point(563, 144)
        Me.btnDistribution.Name = "btnDistribution"
        Me.btnDistribution.Size = New System.Drawing.Size(174, 53)
        Me.btnDistribution.TabIndex = 2
        Me.btnDistribution.Text = "DistributionForm"
        Me.btnDistribution.UseVisualStyleBackColor = True
        '
        'MainMenuForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(787, 453)
        Me.Controls.Add(Me.btnDistribution)
        Me.Controls.Add(Me.btnCrop)
        Me.Controls.Add(Me.btnFarmer)
        Me.Name = "MainMenuForm"
        Me.Text = "MainMenuForm"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnFarmer As Button
    Friend WithEvents btnCrop As Button
    Friend WithEvents btnDistribution As Button
End Class
