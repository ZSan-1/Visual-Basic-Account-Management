Imports ITC124_2024_CS2B_santos.Class1
Public Class frmmain
    Private Sub frmmain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If logintype = "STUDENT" Then
            AccountsToolStripMenuItem.Visible = False
            EquipmentsToolStripMenuItem.Visible = False
            TicketsToolStripMenuItem.Visible = True
        ElseIf logintype = "TECHNICAL" Then
            AccountsToolStripMenuItem.Visible = False
            EquipmentsToolStripMenuItem.Visible = True
            TicketsToolStripMenuItem.Visible = True
        Else
            AccountsToolStripMenuItem.Visible = True
            EquipmentsToolStripMenuItem.Visible = True
            TicketsToolStripMenuItem.Visible = True
        End If
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        Me.Close()
        frmLogin.txtusername.Clear()
        frmLogin.txtpassword.Clear()
        frmLogin.Show()
    End Sub

    Private Sub AccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AccountsToolStripMenuItem.Click
        Dim accountsfrm As New frmaccounts
        accountsfrm.MdiParent = Me
        accountsfrm.Show()
    End Sub
End Class