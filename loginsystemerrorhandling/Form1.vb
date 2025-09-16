Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn.Click
        Dim usern As String
        Dim passw As String
        Try

            If txtbox1.Text = "" Then
                Throw New Exception

            Else
                usern += txtbox1.Text
            End If

            If txtbox2.Text = "" Then
                Throw New Exception

            Else
                passw += txtbox2.Text
            End If

            If usern <> "" And passw <> "" Then
                lblresult.Text = $"Username: {usern} Password: {passw}"
            End If

        Catch ex As Exception
            lblresult.Text = "Field is empty!"

            If usern <> "" And passw <> "" Then
                lblresult.Text = $"Username: {usern} Password: {passw}"
            End If

        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtbox1.TextChanged

    End Sub
End Class
