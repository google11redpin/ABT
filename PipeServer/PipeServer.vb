Imports System.IO
Imports System.IO.Pipes
Imports System.Text

Module PipeServer
    Sub Main()
        Console.WriteLine("Pipe Server started. Waiting for client...")

        While True
            Using server As New NamedPipeServerStream("MyPipe", PipeDirection.In)
                server.WaitForConnection()
                Using reader As New StreamReader(server, Encoding.GetEncoding("shift_jis"))
                    Dim message As String = reader.ReadToEnd()
                    Console.WriteLine("受信データ: " & message)
                End Using
            End Using
        End While
    End Sub
End Module
