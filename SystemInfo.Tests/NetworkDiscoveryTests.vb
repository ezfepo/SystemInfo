Imports System.Net.Sockets
Imports System.Threading

Namespace CDE.SystemInfo.Tests

    Public Class NetworkDiscoveryTests

        Private NotInheritable Class Collector(Of T)
            Implements IProgress(Of T)

            Public ReadOnly Items As New System.Collections.Concurrent.ConcurrentBag(Of T)

            Public Sub Report(ByVal value As T) Implements IProgress(Of T).Report
                Items.Add(value)
            End Sub
        End Class

        <Fact>
        Public Sub A_discovered_host_shows_its_name_or_else_its_address()
            Assert.Equal("pc1", New DiscoveredHost With {.Address = "10.0.0.5", .Name = "pc1"}.Host)
            Assert.Equal("10.0.0.5", New DiscoveredHost With {.Address = "10.0.0.5"}.Host)
        End Sub

        <Fact>
        Public Sub Candidates_never_include_this_computer_or_link_local_addresses()
            Dim oDescription As String = Nothing
            Dim oCandidates As List(Of IPAddress) = NetworkDiscovery.GetCandidates(oDescription)
            Dim oLocal As New HashSet(Of String)
            For Each oNic As System.Net.NetworkInformation.NetworkInterface In System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
                For Each oInfo As System.Net.NetworkInformation.UnicastIPAddressInformation In oNic.GetIPProperties().UnicastAddresses
                    oLocal.Add(oInfo.Address.ToString())
                Next
            Next

            Assert.DoesNotContain(oCandidates, Function(a) oLocal.Contains(a.ToString()))
            Assert.DoesNotContain(oCandidates, Function(a) a.GetAddressBytes()(0) = 169 AndAlso a.GetAddressBytes()(1) = 254)
            Assert.Equal(oCandidates.Count, oCandidates.Select(Function(a) a.ToString()).Distinct().Count())
            If oCandidates.Count = 0 Then
                Assert.Equal(String.Empty, oDescription)
            Else
                Assert.Matches("^\d+\.\d+\.\d+\.\d+/\d+(, \d+\.\d+\.\d+\.\d+/\d+)*$", oDescription)
            End If
        End Sub

        <Fact>
        Public Async Function Scanning_reports_every_address_as_checked() As Task
            Dim oFound As New Collector(Of DiscoveredHost)
            Dim oChecked As New Collector(Of Integer)
            ' TEST-NET-1 addresses never answer: all of them are probed and none is reported.
            Dim oAddresses As New List(Of IPAddress) From {IPAddress.Parse("192.0.2.1"), IPAddress.Parse("192.0.2.2"), IPAddress.Parse("192.0.2.3")}

            Await NetworkDiscovery.ScanAsync(oAddresses, oFound, oChecked, CancellationToken.None)

            Assert.Empty(oFound.Items)
            Assert.Equal({1, 2, 3}, oChecked.Items.OrderBy(Function(n) n).ToArray())
        End Function

        <Fact>
        Public Async Function A_cancelled_scan_stops_without_throwing() As Task
            Dim oFound As New Collector(Of DiscoveredHost)
            Dim oChecked As New Collector(Of Integer)
            Dim oAddresses As New List(Of IPAddress) From {IPAddress.Parse("192.0.2.1"), IPAddress.Parse("192.0.2.2")}
            Using oSource As New CancellationTokenSource
                oSource.Cancel()

                Await NetworkDiscovery.ScanAsync(oAddresses, oFound, oChecked, oSource.Token)
            End Using

            Assert.Empty(oFound.Items)
            Assert.Empty(oChecked.Items)
        End Function

        <Fact>
        Public Async Function A_scan_of_nothing_finishes_immediately() As Task
            Await NetworkDiscovery.ScanAsync(New List(Of IPAddress), New Collector(Of DiscoveredHost), New Collector(Of Integer), CancellationToken.None)
        End Function

    End Class

End Namespace
