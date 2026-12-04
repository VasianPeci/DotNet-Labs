<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        labelFTI = New Label()
        buttonX = New Button()
        buttonY = New Button()
        buttonRivendos = New Button()
        labelHapi = New Label()
        numericHapi = New NumericUpDown()
        labelStatusi = New Label()
        CType(numericHapi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' labelFTI
        ' 
        labelFTI.AutoSize = True
        labelFTI.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        labelFTI.ForeColor = Color.Black
        labelFTI.Location = New Point(303, 189)
        labelFTI.Name = "labelFTI"
        labelFTI.Size = New Size(80, 54)
        labelFTI.TabIndex = 0
        labelFTI.Text = "FTI"
        ' 
        ' buttonX
        ' 
        buttonX.Location = New Point(104, 38)
        buttonX.Name = "buttonX"
        buttonX.Size = New Size(94, 29)
        buttonX.TabIndex = 1
        buttonX.Text = "Leviz X"
        buttonX.UseVisualStyleBackColor = True
        ' 
        ' buttonY
        ' 
        buttonY.Location = New Point(272, 38)
        buttonY.Name = "buttonY"
        buttonY.Size = New Size(94, 29)
        buttonY.TabIndex = 2
        buttonY.Text = "Leviz Y"
        buttonY.UseVisualStyleBackColor = True
        ' 
        ' buttonRivendos
        ' 
        buttonRivendos.Location = New Point(516, 40)
        buttonRivendos.Name = "buttonRivendos"
        buttonRivendos.Size = New Size(94, 29)
        buttonRivendos.TabIndex = 3
        buttonRivendos.Text = "Rivendos"
        buttonRivendos.UseVisualStyleBackColor = True
        ' 
        ' labelHapi
        ' 
        labelHapi.AutoSize = True
        labelHapi.Location = New Point(73, 101)
        labelHapi.Name = "labelHapi"
        labelHapi.Size = New Size(44, 20)
        labelHapi.TabIndex = 4
        labelHapi.Text = "Hapi:"
        ' 
        ' numericHapi
        ' 
        numericHapi.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        numericHapi.Location = New Point(170, 103)
        numericHapi.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numericHapi.Name = "numericHapi"
        numericHapi.Size = New Size(150, 27)
        numericHapi.TabIndex = 5
        numericHapi.Value = New Decimal(New Integer() {20, 0, 0, 0})
        ' 
        ' labelStatusi
        ' 
        labelStatusi.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        labelStatusi.AutoSize = True
        labelStatusi.Font = New Font("Segoe UI", 10F)
        labelStatusi.Location = New Point(51, 386)
        labelStatusi.Name = "labelStatusi"
        labelStatusi.Size = New Size(74, 23)
        labelStatusi.TabIndex = 6
        labelStatusi.Text = "X: 0, Y: 0"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(682, 453)
        Controls.Add(labelStatusi)
        Controls.Add(numericHapi)
        Controls.Add(labelHapi)
        Controls.Add(buttonRivendos)
        Controls.Add(buttonY)
        Controls.Add(buttonX)
        Controls.Add(labelFTI)
        MinimumSize = New Size(450, 300)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Levizja e Label - VB"
        CType(numericHapi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents labelFTI As Label
    Friend WithEvents buttonX As Button
    Friend WithEvents buttonY As Button
    Friend WithEvents buttonRivendos As Button
    Friend WithEvents labelHapi As Label
    Friend WithEvents numericHapi As NumericUpDown
    Friend WithEvents labelStatusi As Label

End Class
