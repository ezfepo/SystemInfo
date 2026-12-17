Namespace CDE.SystemInfo.Tests

    Public Class AppConfigurationTests

        <Theory>
        <InlineData(Nothing)>
        <InlineData("")>
        <InlineData("   ")>
        Public Sub No_configured_folder_means_the_application_folder(ByVal pConfigured As String)
            Assert.Equal(AppDomain.CurrentDomain.BaseDirectory, AppConfiguration.ResolveOutputFolder(pConfigured))
        End Sub

        <Fact>
        Public Sub A_configured_folder_is_returned_as_a_full_path()
            Dim oFolder As String = IO.Path.Combine(IO.Path.GetTempPath(), "reports", "..", "xml")

            Assert.Equal(IO.Path.GetFullPath(oFolder), AppConfiguration.ResolveOutputFolder(oFolder))
            Assert.Equal(IO.Path.GetFullPath("xml"), AppConfiguration.ResolveOutputFolder("xml"))
        End Sub

        <Theory>
        <InlineData("dark", "light", "dark")>
        <InlineData("auto", "dark", "auto")>
        <InlineData("", "dark", "dark")>
        <InlineData(Nothing, " Light ", "light")>
        <InlineData("", "purple", "auto")>
        <InlineData("", "", "auto")>
        <InlineData(Nothing, Nothing, "auto")>
        Public Sub The_theme_chosen_in_the_UI_wins_over_appsettings(ByVal pUser As String, ByVal pConfigured As String, ByVal pExpected As String)
            Assert.Equal(pExpected, AppConfiguration.ResolveTheme(pUser, pConfigured))
        End Sub

    End Class

End Namespace
