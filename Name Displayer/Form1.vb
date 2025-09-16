Public Class Form1
    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click

        Dim userName As String = txtName.Text.Trim()


        If userName = "" Then
            lblName.Text = "Please enter your name."
        Else

            lblName.Text = "Hello, " & userName & "!"
        End If
    End Sub

End Class