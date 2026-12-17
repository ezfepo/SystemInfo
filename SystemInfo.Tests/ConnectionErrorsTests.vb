Imports System.Runtime.InteropServices

Namespace CDE.SystemInfo.Tests

    Public Class ConnectionErrorsTests

        <Fact>
        Public Sub A_name_that_does_not_resolve_says_so()
            Dim oMessage As String = ConnectionErrors.Describe(New TargetUnreachableException("pc1", TargetUnreachableException.ReasonEnum.NameNotFound, Nothing))

            Assert.StartsWith("The computer name could not be found on the network.", oMessage)
        End Sub

        <Fact>
        Public Sub No_response_points_to_the_firewall_rules()
            Dim oMessage As String = ConnectionErrors.Describe(New TargetUnreachableException("pc1", TargetUnreachableException.ReasonEnum.NoResponse, Nothing))

            Assert.StartsWith("Cannot reach the computer.", oMessage)
            Assert.Contains("firewall", oMessage)
        End Sub

        <Theory>
        <InlineData(&H80070005, "Access denied.")>
        <InlineData(&H8007052E, "The user name or password is incorrect.")>
        <InlineData(&H800706BA, "Cannot reach the computer.")>
        <InlineData(&H800706BE, "Cannot reach the computer.")>
        <InlineData(&H80070776, "Cannot reach the computer.")>
        <InlineData(&H800706B5, "Cannot reach the computer.")>
        Public Sub Known_com_errors_get_a_friendly_message(ByVal pCode As Integer, ByVal pStart As String)
            Dim oMessage As String = ConnectionErrors.Describe(New COMException("raw text", pCode))

            Assert.StartsWith(pStart, oMessage)
        End Sub

        <Fact>
        Public Sub An_unknown_com_error_keeps_its_own_message()
            Dim oMessage As String = ConnectionErrors.Describe(New COMException("something odd", &H80041001))

            Assert.StartsWith("something odd", oMessage)
        End Sub

        <Fact>
        Public Sub Unauthorized_access_and_timeouts_are_translated()
            Assert.StartsWith("Access denied.", ConnectionErrors.Describe(New UnauthorizedAccessException()))
            Assert.StartsWith("The computer did not respond in time.", ConnectionErrors.Describe(New TimeoutException()))
        End Sub

        <Fact>
        Public Sub An_aggregate_exception_is_unwrapped()
            Dim oMessage As String = ConnectionErrors.Describe(New AggregateException(New UnauthorizedAccessException()))

            Assert.StartsWith("Access denied.", oMessage)
            Assert.Contains("UnauthorizedAccessException", oMessage)
        End Sub

        <Fact>
        Public Sub The_technical_details_are_appended_for_diagnosis()
            Dim oMessage As String = ConnectionErrors.Describe(New COMException("  raw text  ", &H8007052E))

            Assert.Contains(Environment.NewLine + Environment.NewLine + "Details: COMException 0x8007052E: raw text", oMessage)
        End Sub

        <Fact>
        Public Sub When_the_message_is_not_translated_it_is_not_repeated_in_the_details()
            Dim oMessage As String = ConnectionErrors.Describe(New InvalidOperationException("plain"))

            Assert.Equal("plain" + Environment.NewLine + Environment.NewLine + "Details: InvalidOperationException 0x80131509", oMessage)
        End Sub

    End Class

End Namespace
