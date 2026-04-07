Imports ITC124_2024_CS2B_santos.Class1
Public Class frmLogin
    Private errorcount As Integer
    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        errorcount = 0
        ErrorProvider1.Clear()
        If String.IsNullOrEmpty(txtusername.Text) Then
            ErrorProvider1.SetError(txtusername, "Username is empty")
            errorcount = errorcount + 1
        End If
        If String.IsNullOrEmpty(txtpassword.Text) Then
            ErrorProvider1.SetError(txtpassword, "Password is empty")
            errorcount = errorcount + 1
        End If
        If errorcount = 0 Then
            Try
                DSRec.Clear()
                DSRec = GetDataTable("SELECT * FROM tblaccounts WHERE username = '" + txtusername.Text + "' AND PASSWORD = '" + txtpassword.Text + "' AND status = 'ACTIVE'")
                If DSRec.Rows.Count > 0 Then
                    frmmain.lblusername.Text = "Username: " + txtusername.Text
                    frmmain.lblusertype.Text = "Usertype: " + DSRec.Rows(0).Item("usertype").ToString
                    loginuser = txtusername.Text
                    logintype = DSRec.Rows(0).Item("usertype").ToString
                    frmmain.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Incorrect username or password or account is inactive", "Message", MessageBoxButtons.OK,
                                MessageBoxIcon.Stop)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error on btnlogin_Click", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        ErrorProvider1.Clear()
        txtusername.Clear()
        txtpassword.Clear()
        txtusername.Select()
    End Sub

    Private Sub cbshow_CheckedChanged(sender As Object, e As EventArgs) Handles cbshow.CheckedChanged
        If cbshow.Checked Then
            txtpassword.PasswordChar = ""
        Else
            txtpassword.PasswordChar = "*"
        End If
    End Sub

    Private Sub txtpassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpassword.KeyPress
        If Asc(e.KeyChar) = 13 Then
            btnlogin_Click(sender, e)
        End If
    End Sub

End Class