Imports System.Net

Namespace CDE.SystemInfo.Tests

    Public Class RemoteTargetTests

        <Theory>
        <InlineData("")>
        <InlineData("   ")>
        <InlineData(".")>
        <InlineData("localhost")>
        <InlineData("LOCALHOST")>
        <InlineData("127.0.0.1")>
        <InlineData("127.5.5.5")>
        <InlineData("::1")>
        Public Sub These_hosts_are_this_computer(ByVal pHost As String)
            Assert.True(New RemoteTarget With {.Host = pHost}.IsLocal)
        End Sub

        <Fact>
        Public Sub A_null_host_and_the_machine_name_are_local()
            Assert.True(New RemoteTarget With {.Host = Nothing}.IsLocal)
            Assert.True(New RemoteTarget With {.Host = Environment.MachineName.ToLowerInvariant()}.IsLocal)
            Assert.True(RemoteTarget.Local.IsLocal)
        End Sub

        <Fact>
        Public Sub An_address_of_this_computer_is_local()
            For Each oAddress As IPAddress In Dns.GetHostAddresses(Dns.GetHostName())
                Assert.True(New RemoteTarget With {.Host = oAddress.ToString()}.IsLocal, oAddress.ToString())
            Next
        End Sub

        <Theory>
        <InlineData("8.8.8.8")>
        <InlineData("some-other-pc")>
        <InlineData("192.0.2.1")>
        Public Sub Other_hosts_are_remote(ByVal pHost As String)
            Assert.False(New RemoteTarget With {.Host = pHost}.IsLocal)
        End Sub

        <Fact>
        Public Sub DisplayName_is_the_machine_name_locally_and_the_trimmed_host_remotely()
            Assert.Equal(Environment.MachineName, New RemoteTarget With {.Host = "localhost"}.DisplayName)
            Assert.Equal("pc-oficina", New RemoteTarget With {.Host = "  pc-oficina "}.DisplayName)
        End Sub

        <Fact>
        Public Sub Remote_connections_use_the_credentials_and_packet_privacy()
            Dim oTarget As New RemoteTarget With {.Host = "pc-oficina", .UserName = "systeminfo"}

            Dim oOptions As System.Management.ConnectionOptions = oTarget.BuildConnectionOptions()

            Assert.Equal("systeminfo", oOptions.Username)
            Assert.Equal(System.Management.AuthenticationLevel.PacketPrivacy, oOptions.Authentication)
            Assert.Equal(System.Management.ImpersonationLevel.Impersonate, oOptions.Impersonation)
            Assert.True(oOptions.EnablePrivileges)
            Assert.Equal(TimeSpan.FromSeconds(15), oOptions.Timeout)
        End Sub

        <Fact>
        Public Sub Local_connections_never_send_credentials()
            Dim oTarget As New RemoteTarget With {.Host = "localhost", .UserName = "ignored"}

            Assert.True(String.IsNullOrEmpty(oTarget.BuildConnectionOptions().Username))
        End Sub

        <Fact>
        Public Sub Remote_connections_without_a_user_name_use_the_current_identity()
            Assert.True(String.IsNullOrEmpty(New RemoteTarget With {.Host = "pc-oficina"}.BuildConnectionOptions().Username))
        End Sub

        <Fact>
        Public Sub The_scope_path_is_local_or_points_at_the_host()
            Assert.Equal("\\pc-oficina\root\CIMV2", New RemoteTarget With {.Host = " pc-oficina "}.CreateScope("root\CIMV2").Path.Path)
            Assert.Equal("\\.\root\CIMV2", New RemoteTarget With {.Host = "localhost"}.CreateScope("root\CIMV2").Path.Path)
        End Sub

        <Fact>
        Public Sub EnsureReachable_does_nothing_for_this_computer()
            RemoteTarget.Local.EnsureReachable()
        End Sub

        <Fact>
        Public Sub EnsureReachable_fails_fast_for_a_name_that_does_not_exist()
            Dim oTarget As New RemoteTarget With {.Host = "no-such-computer.invalid"}

            Dim oException As TargetUnreachableException = Assert.Throws(Of TargetUnreachableException)(Sub() oTarget.EnsureReachable())

            Assert.Contains("no-such-computer.invalid", oException.Message)
        End Sub

        <Fact>
        Public Sub CheckPort_succeeds_when_something_is_listening()
            Dim oListener As New Sockets.TcpListener(IPAddress.Loopback, 0)
            oListener.Start()
            Try
                RemoteTarget.CheckPort("127.0.0.1", CType(oListener.LocalEndpoint, IPEndPoint).Port, 3)
            Finally
                oListener.Stop()
            End Try
        End Sub

        <Fact>
        Public Sub CheckPort_reports_no_response_when_the_port_is_closed()
            Dim oListener As New Sockets.TcpListener(IPAddress.Loopback, 0)
            oListener.Start()
            Dim oPort As Integer = CType(oListener.LocalEndpoint, IPEndPoint).Port
            oListener.Stop()

            Dim oException As TargetUnreachableException = Assert.Throws(Of TargetUnreachableException)(Sub() RemoteTarget.CheckPort("127.0.0.1", oPort, 3))

            Assert.Equal(TargetUnreachableException.ReasonEnum.NoResponse, oException.Reason)
            Assert.Contains("127.0.0.1", oException.Message)
        End Sub

        <Fact>
        Public Sub CheckPort_reports_name_not_found_for_an_unknown_host()
            Dim oException As TargetUnreachableException = Assert.Throws(Of TargetUnreachableException)(Sub() RemoteTarget.CheckPort("no-such-computer.invalid", 135, 3))

            Assert.Equal(TargetUnreachableException.ReasonEnum.NameNotFound, oException.Reason)
        End Sub

        <Fact>
        Public Sub The_exception_message_depends_on_the_reason()
            Dim oMissing As New TargetUnreachableException("pc1", TargetUnreachableException.ReasonEnum.NameNotFound, Nothing)
            Dim oSilent As New TargetUnreachableException("pc1", TargetUnreachableException.ReasonEnum.NoResponse, Nothing)

            Assert.Equal("Computer 'pc1' not found.", oMissing.Message)
            Assert.Equal("Computer 'pc1' did not respond on port 135.", oSilent.Message)
            Assert.Equal(TargetUnreachableException.ReasonEnum.NameNotFound, oMissing.Reason)
        End Sub

    End Class

End Namespace
