Namespace CDE.SystemInfo.Tests

    ''' <summary>RecentTargets reads and writes a file; the tests point it at a temporary one.</summary>
    <Collection("UserFiles")>
    Public Class RecentTargetsTests
        Implements IDisposable

        Private ReadOnly _Folder As String = IO.Path.Combine(IO.Path.GetTempPath(), "SystemInfoTests-" + Guid.NewGuid().ToString("N"))

        Public Sub New()
            RecentTargets.FilePathOverride = IO.Path.Combine(_Folder, "sub", "recent-targets.json")
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            RecentTargets.FilePathOverride = String.Empty
            If IO.Directory.Exists(_Folder) Then IO.Directory.Delete(_Folder, True)
        End Sub

        <Fact>
        Public Sub Load_WithoutFile_ReturnsEmptyList()
            Assert.Empty(RecentTargets.Load())
        End Sub

        <Fact>
        Public Sub Remember_CreatesFolderAndKeepsHostAndUser()
            RecentTargets.Remember("PC1", "admin")

            Dim oEntries As List(Of RecentTargets.Entry) = RecentTargets.Load()
            Assert.Single(oEntries)
            Assert.Equal("PC1", oEntries(0).Host)
            Assert.Equal("admin", oEntries(0).UserName)
        End Sub

        <Fact>
        Public Sub Remember_SameHostDifferentCase_MovesItToTheTopWithoutDuplicating()
            RecentTargets.Remember("PC1", "a")
            RecentTargets.Remember("PC2", "b")
            RecentTargets.Remember("pc1", "c")

            Dim oEntries As List(Of RecentTargets.Entry) = RecentTargets.Load()
            Assert.Equal(2, oEntries.Count)
            Assert.Equal("pc1", oEntries(0).Host)
            Assert.Equal("c", oEntries(0).UserName)
            Assert.Equal("PC2", oEntries(1).Host)
        End Sub

        <Fact>
        Public Sub Remember_KeepsAtMostTenEntries_NewestFirst()
            For i As Integer = 1 To 12
                RecentTargets.Remember("PC" + i.ToString(), "u")
            Next

            Dim oEntries As List(Of RecentTargets.Entry) = RecentTargets.Load()
            Assert.Equal(10, oEntries.Count)
            Assert.Equal("PC12", oEntries(0).Host)
            Assert.Equal("PC3", oEntries(9).Host)
        End Sub

        <Fact>
        Public Sub Load_CorruptFile_ReturnsEmptyList()
            IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(RecentTargets.FilePathOverride))
            IO.File.WriteAllText(RecentTargets.FilePathOverride, "{ not json")

            Assert.Empty(RecentTargets.Load())
        End Sub

        <Fact>
        Public Sub Load_JsonNull_ReturnsEmptyList()
            IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(RecentTargets.FilePathOverride))
            IO.File.WriteAllText(RecentTargets.FilePathOverride, "null")

            Assert.Empty(RecentTargets.Load())
        End Sub

        <Fact>
        Public Sub Entry_ToString_IsTheHost()
            Assert.Equal("PC1", New RecentTargets.Entry With {.Host = "PC1"}.ToString())
        End Sub
    End Class

End Namespace
