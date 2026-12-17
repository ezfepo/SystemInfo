Namespace CDE.SystemInfo.Tests

    Public Class ProcessorSupportTests

        Private Shared Function VerdictOf(ByVal pName As String) As String
            Return ProcessorSupport.Check(pName).Verdict.ToString()
        End Function

        <Theory>
        <InlineData("Intel(R) Core(TM) i7-10510U CPU @ 1.80GHz", "Supported")>
        <InlineData("Intel(R) Core(TM) i5-8250U CPU @ 1.60GHz", "Supported")>
        <InlineData("Intel(R) Core(TM) i7-1165G7 @ 2.80GHz", "Supported")>
        <InlineData("12th Gen Intel(R) Core(TM) i5-12400", "Supported")>
        <InlineData("Intel(R) Core(TM) i9-7900X CPU @ 3.30GHz", "Supported")>
        <InlineData("Intel(R) Core(TM) i7-7700 CPU @ 3.60GHz", "NotSupported")>
        <InlineData("Intel(R) Core(TM) i5-6200U CPU @ 2.30GHz", "NotSupported")>
        <InlineData("Intel(R) Core(TM) i5 CPU 750 @ 2.67GHz", "NotSupported")>
        <InlineData("Intel(R) Core(TM)2 Duo CPU E8400 @ 3.00GHz", "NotSupported")>
        <InlineData("Intel(R) Atom(TM) CPU N270 @ 1.60GHz", "NotSupported")>
        <InlineData("Intel(R) Core(TM) i7-99900K CPU", "SupportedByGeneration")>
        <InlineData("Intel(R) Core(TM) Ultra 7 155H", "SupportedByGeneration")>
        <InlineData("Intel(R) Core(TM) 5 120U", "SupportedByGeneration")>
        <InlineData("Intel(R) Pentium(R) 4 CPU 3.00GHz", "NotSupported")>
        <InlineData("Intel(R) Celeron(R) CPU G530 @ 2.40GHz", "NotSupported")>
        <InlineData("Intel(R) Celeron(R) CPU N2840 @ 2.16GHz", "NotSupported")>
        <InlineData("Intel(R) Xeon(R) CPU E5-2680 v4 @ 2.40GHz", "NotSupported")>
        <InlineData("Intel(R) Xeon(R) Gold 6130 CPU @ 2.10GHz", "Unknown")>
        <InlineData("Intel(R) Something Unrecognizable", "Unknown")>
        Public Sub Intel_processors(ByVal pName As String, ByVal pExpected As String)
            Assert.Equal(pExpected, VerdictOf(pName))
        End Sub

        <Theory>
        <InlineData("AMD Ryzen 5 3600 6-Core Processor", "Supported")>
        <InlineData("AMD Ryzen 7 5800X 8-Core Processor", "Supported")>
        <InlineData("AMD Ryzen 5 1600 Six-Core Processor", "NotSupported")>
        <InlineData("AMD Ryzen 9 9999X 16-Core Processor", "SupportedByGeneration")>
        <InlineData("AMD Ryzen AI 9 HX 370 w/ Radeon 890M", "SupportedByGeneration")>
        <InlineData("AMD FX(tm)-8350 Eight-Core Processor", "NotSupported")>
        <InlineData("AMD Phenom(tm) II X4 955 Processor", "NotSupported")>
        <InlineData("AMD Sempron(tm) Processor 3000+", "NotSupported")>
        <InlineData("AMD Athlon(tm) II X2 250 Processor", "NotSupported")>
        <InlineData("AMD Ryzen Threadripper 1950X 16-Core Processor", "Unknown")>
        <InlineData("AMD Something Else", "Unknown")>
        Public Sub Amd_processors(ByVal pName As String, ByVal pExpected As String)
            Assert.Equal(pExpected, VerdictOf(pName))
        End Sub

        <Theory>
        <InlineData("QEMU Virtual CPU version 2.5+")>
        <InlineData("Apple M2")>
        <InlineData("")>
        <InlineData("   ")>
        <InlineData(Nothing)>
        Public Sub Other_processors_are_not_checked(ByVal pName As String)
            Dim oResult As ProcessorSupport.Result = ProcessorSupport.Check(pName)

            Assert.Equal("Unknown", oResult.Verdict.ToString())
            Assert.StartsWith("Not checked", oResult.Detail)
        End Sub

        <Fact>
        Public Sub The_detail_names_the_model_and_the_reason()
            Dim oOk As ProcessorSupport.Result = ProcessorSupport.Check("Intel(R) Core(TM) i7-10510U CPU @ 1.80GHz")
            Dim oOld As ProcessorSupport.Result = ProcessorSupport.Check("Intel(R) Core(TM) i7-7700 CPU @ 3.60GHz")
            Dim oNewer As ProcessorSupport.Result = ProcessorSupport.Check("Intel(R) Core(TM) i7-99900K CPU")

            Assert.Contains("10th generation Core i7 is in Microsoft's list", oOk.Detail)
            Assert.Contains("7th generation", oOld.Detail)
            Assert.Contains("8th generation or newer", oOld.Detail)
            Assert.Contains("newer than Microsoft's list", oNewer.Detail)
        End Sub

        <Theory>
        <InlineData("Intel(R) Core(TM) i7-1165G7", "11th")>
        <InlineData("Intel(R) Core(TM) i7-10510U", "10th")>
        <InlineData("Intel(R) Core(TM) i5-8250U", "8th")>
        <InlineData("Intel(R) Core(TM) i5-6200U", "6th")>
        <InlineData("Intel(R) Core(TM) i7-720QM", "1st")>
        Public Sub Generations_are_read_from_the_model_number_and_named_with_ordinals(ByVal pName As String, ByVal pOrdinal As String)
            Assert.Contains(pOrdinal + " generation", ProcessorSupport.Check(pName).Detail)
        End Sub

        <Theory>
        <InlineData("Intel(R) Core(TM) i7-2630QM", "2nd")>
        <InlineData("Intel(R) Core(TM) i7-3770", "3rd")>
        Public Sub Second_and_third_generation_ordinals(ByVal pName As String, ByVal pOrdinal As String)
            Assert.Contains(pOrdinal + " generation", ProcessorSupport.Check(pName).Detail)
        End Sub

    End Class

End Namespace
