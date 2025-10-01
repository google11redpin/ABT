Imports System.IO.Pipes
Imports System.Text

Module EntryPoint
    Sub Main(args As String())
        If args.Length > 0 AndAlso args(0).ToLower() = "server" Then
            RunServer()
        Else
            RunClient()
        End If
    End Sub

    ' -------------------------
    ' サーバー側（受信）
    ' -------------------------
    Private Sub RunServer()
        Console.WriteLine("=== PipeServer started ===")
        While True
            Using pipeServer As New NamedPipeServerStream("MyPipe", PipeDirection.In, -1, PipeTransmissionMode.Byte, PipeOptions.None, 1024, 1024)
                Console.WriteLine("Waiting for client connection...")
                pipeServer.WaitForConnection()

                Dim buffer(1024) As Byte
                Dim bytesRead As Integer = pipeServer.Read(buffer, 0, buffer.Length)
                If bytesRead > 0 Then
                    Dim message As String = Encoding.GetEncoding("shift_jis").GetString(buffer, 0, bytesRead)
                    Console.WriteLine("Received: " & message)
                Else
                    Exit While
                End If

                pipeServer.Disconnect() ' クライアントとの接続を切断
            End Using
        End While
        Console.WriteLine("Server finished. Press Enter to exit.")
        Console.ReadLine()
    End Sub

    ' -------------------------
    ' クライアント側（送信）
    ' -------------------------
    Private Sub RunClient()
        Console.WriteLine("=== TestClient started ===")
        Dim sender As New NamedPipeSender()

        ' テスト送信
        Console.WriteLine("DateRight動作確認")
        sender.DateRight(
            "NG", "123", "PROC01", "SUCCESS", "D001",
             "INFO", "20250101", "20251231",
            "TICKET_A", "エラーなし", "詳細なし", "対応不要"
        )


        Console.WriteLine("BackEvent動作確認")
        sender.BackEvent(
            "NG", "123", "PROC01", "SUCCESS", "D001",
            "INFO", "20250101", "20251231",
            "TICKET_A", "エラーなし", "詳細なし", "対応不要"
        )

        Console.WriteLine("SendEventAbtTicketGateJudgmentTanking動作確認")
        sender.SendEventAbtTicketGateJudgmentTanking("0", "15")

        Console.WriteLine("SendErrorNotification動作確認")
        sender.SendErrorNotification("0", "0")

        Console.WriteLine("SendEventAbtStatusChange動作確認")
        sender.SendEventAbtStatusChange("1", "1", "1")

        Console.WriteLine("SendEventAbtInitialData動作確認")
        sender.SendEventAbtInitialData()

        Console.WriteLine("SendEventAbtAuthenticationData動作確認")
        sender.SendEventAbtAuthenticationData("NG", "123", "PROC01", "SUCCESS", "D001", "INFO", "20250101", "20251231", "TICKET_A")

        Console.WriteLine("SendErrorAbtAuthenticationData動作確認")
        sender.SendErrorAbtAuthenticationData("NG", "123", "PROC01", "SUCCESS", "D001", "INFO", "20250101", "20251231", "TICKET_A")


        Console.WriteLine("Client finished. Press Enter to exit.")
        Console.ReadLine()
    End Sub
End Module
