Imports System.Data.OleDb
Imports System.Data

Public Class DatabaseHelper
    ' Correct path to your Access database (match actual filename provided)
    Private ReadOnly connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\DurbanGreenHarvest.accdb;"



    Public Function GetData(query As String, Optional parameters As List(Of OleDbParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Using cmd As New OleDbCommand(query, conn)
                If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters.ToArray())
                Using adapter As New OleDbDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function ExecuteNonQuery(query As String, Optional parameters As List(Of OleDbParameter) = Nothing) As Boolean
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Using cmd As New OleDbCommand(query, conn)
                If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters.ToArray())
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function
End Class
