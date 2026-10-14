<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPageWeb
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Navigateur = New Microsoft.Web.WebView2.WinForms.WebView2()
        CType(Navigateur, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' Navigateur
        '
        Navigateur.Dock = DockStyle.Fill
        Navigateur.Location = New Point(0, 0)
        Navigateur.Name = "Navigateur"
        Navigateur.Size = New Size(1200, 900)
        Navigateur.TabIndex = 0
        '
        ' FormPageWeb
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1200, 900)
        Controls.Add(Navigateur)
        FormBorderStyle = FormBorderStyle.None
        Name = "FormPageWeb"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        Text = "Lecture d'une page"
        CType(Navigateur, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Navigateur As Microsoft.Web.WebView2.WinForms.WebView2
End Class
