Public Class Form1
    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        Try
            Dim age As Integer = Convert.ToInt32(txtAge.Text)

            If age < 0 Then
                Throw New ApplicationException("Age cannot be negative.")
            End If

            lblResult.Text = "Your age is " & age
        Catch ex As FormatException
            lblResult.Text = "Please enter numbers only."
        Catch ex As ApplicationException
            lblResult.Text = ex.Message
        End Try
    End Sub
End Class
