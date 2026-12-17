Namespace CDE.SystemInfo.Tests

    ''' <summary>UserSettings keeps state in a module and a file; the tests point it at a temporary file.</summary>
    <Collection("UserFiles")>
    Public Class UserSettingsTests
        Implements IDisposable

        Private ReadOnly _Folder As String = IO.Path.Combine(IO.Path.GetTempPath(), "SystemInfoTests-" + Guid.NewGuid().ToString("N"))
        Private ReadOnly _File As String

        Public Sub New()
            _File = IO.Path.Combine(_Folder, "sub", "settings.json")
            UserSettings.FilePathOverride = _File
            UserSettings.Reload()
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            UserSettings.FilePathOverride = String.Empty
            UserSettings.Reload()
            If IO.Directory.Exists(_Folder) Then IO.Directory.Delete(_Folder, True)
        End Sub

        <Fact>
        Public Sub Theme_WithoutFile_IsEmpty()
            Assert.Equal(String.Empty, UserSettings.Theme)
        End Sub

        <Theory>
        <InlineData("Dark", "dark")>
        <InlineData("  LIGHT ", "light")>
        <InlineData("auto", "auto")>
        <InlineData("purple", "")>
        <InlineData("", "")>
        <InlineData(Nothing, "")>
        Public Sub Theme_Set_NormalizesValue(ByVal pValue As String, ByVal pExpected As String)
            UserSettings.Theme = pValue

            Assert.Equal(pExpected, UserSettings.Theme)
        End Sub

        <Fact>
        Public Sub Theme_Set_PersistsAndIsReadBackAfterReload()
            UserSettings.Theme = "dark"
            UserSettings.Reload()

            Assert.True(IO.File.Exists(_File))
            Assert.Equal("dark", UserSettings.Theme)
        End Sub

        <Fact>
        Public Sub Theme_FileWithUnknownValue_IsIgnored()
            IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(_File))
            IO.File.WriteAllText(_File, "{""Theme"":""neon""}")
            UserSettings.Reload()

            Assert.Equal(String.Empty, UserSettings.Theme)
        End Sub

        <Fact>
        Public Sub Theme_CorruptFile_IsEmpty()
            IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(_File))
            IO.File.WriteAllText(_File, "{ not json")
            UserSettings.Reload()

            Assert.Equal(String.Empty, UserSettings.Theme)
        End Sub
    End Class

End Namespace
