Imports Microsoft.Extensions.Configuration

Public Module AppConfiguration

    Private ReadOnly _Configuration As IConfigurationRoot = New ConfigurationBuilder() _
        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory) _
        .AddJsonFile("appsettings.json", optional:=True, reloadOnChange:=False) _
        .Build()

    ''' <summary>
    ''' Folder where XML reports are generated and searched for.
    ''' If "OutputFolder" is not configured (or is empty) in appsettings.json, the application folder is used.
    ''' </summary>
    Public ReadOnly Property OutputFolder() As String
        Get
            Return ResolveOutputFolder(_Configuration("OutputFolder"))
        End Get
    End Property

    Friend Function ResolveOutputFolder(ByVal pConfigured As String) As String
        If String.IsNullOrWhiteSpace(pConfigured) Then
            Return AppDomain.CurrentDomain.BaseDirectory
        End If
        Return IO.Path.GetFullPath(pConfigured)
    End Function

    ''' <summary>
    ''' Color theme: "light", "dark" or "auto" (default; follows the Windows app mode). The choice the user
    ''' made in the UI wins; otherwise "Theme" in appsettings.json is used, lower-cased. Any other value means "auto".
    ''' </summary>
    Public ReadOnly Property Theme() As String
        Get
            Return ResolveTheme(UserSettings.Theme, _Configuration("Theme"))
        End Get
    End Property

    Friend Function ResolveTheme(ByVal pUserTheme As String, ByVal pConfigured As String) As String
        If Not String.IsNullOrEmpty(pUserTheme) Then Return pUserTheme

        Dim oTheme As String = If(pConfigured, String.Empty).Trim().ToLowerInvariant()
        Return If(oTheme = "light" OrElse oTheme = "dark", oTheme, "auto")
    End Function

End Module
