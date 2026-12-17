Namespace CDE.SystemInfo.Tests

    Public Class ListViewSorterTests

        Private Shared Function Item(ParamArray pTexts() As String) As ListViewItem
            Return New ListViewItem(pTexts)
        End Function

        Private Shared Function Sorted(ByVal pColumn As Integer, ByVal pOrder As SortOrder, ByVal ParamArray pValues() As String) As String()
            Dim oItems As New List(Of ListViewItem)
            For Each oValue As String In pValues
                oItems.Add(Item("name", oValue))
            Next
            Dim oSorter As New ListViewSorter(pColumn, pOrder)
            oItems.Sort(Function(a, b) oSorter.Compare(a, b))
            Return oItems.Select(Function(i) i.SubItems(1).Text).ToArray()
        End Function

        <Fact>
        Public Sub Numbers_sort_numerically_not_alphabetically()
            Assert.Equal({"2", "10", "100"}, Sorted(1, SortOrder.Ascending, "100", "2", "10"))
            Assert.Equal({"100", "10", "2"}, Sorted(1, SortOrder.Descending, "100", "2", "10"))
        End Sub

        <Fact>
        Public Sub Dates_sort_chronologically()
            Assert.Equal({"2020-01-05", "2021-03-01", "2022-12-31"}, Sorted(1, SortOrder.Ascending, "2022-12-31", "2020-01-05", "2021-03-01"))
            Assert.Equal({"2022-12-31", "2021-03-01", "2020-01-05"}, Sorted(1, SortOrder.Descending, "2022-12-31", "2020-01-05", "2021-03-01"))
        End Sub

        <Fact>
        Public Sub Text_sorts_alphabetically()
            Assert.Equal({"alpha", "beta", "gamma"}, Sorted(1, SortOrder.Ascending, "gamma", "alpha", "beta"))
            Assert.Equal({"gamma", "beta", "alpha"}, Sorted(1, SortOrder.Descending, "gamma", "alpha", "beta"))
        End Sub

        <Fact>
        Public Sub A_missing_sub_item_counts_as_empty()
            Dim oSorter As New ListViewSorter(3, SortOrder.Ascending)

            Assert.Equal(0, oSorter.Compare(Item("a"), Item("b")))
            Assert.True(oSorter.Compare(Item("a", "", "", "x"), Item("b")) > 0)
        End Sub

        <Fact>
        Public Sub Sort_marks_the_header_and_toggles_the_direction()
            ' The native control only reorders once it has a window handle; here the header marker and the comparer are checked.
            Using oList As New ListView
                oList.Columns.Add("Name")
                oList.Columns.Add("Size")
                oList.Items.Add(Item("a", "2"))
                oList.Items.Add(Item("b", "10"))
                Dim oSorting As ColumnHeader = Nothing

                ListViewSorter.Sort(oList, oSorting, 1)
                Assert.Equal("> Size", oSorting.Text)
                Assert.IsType(Of ListViewSorter)(oList.ListViewItemSorter)

                ListViewSorter.Sort(oList, oSorting, 1)
                Assert.Equal("< Size", oSorting.Text)

                ListViewSorter.Sort(oList, oSorting, 0)
                Assert.Equal("> Name", oSorting.Text)
                Assert.Equal("Size", oList.Columns(1).Text)
            End Using
        End Sub

        <Fact>
        Public Sub ClearSort_removes_the_marker_and_the_sorter()
            Using oList As New ListView
                oList.Columns.Add("Name")
                Dim oSorting As ColumnHeader = Nothing
                ListViewSorter.Sort(oList, oSorting, 0)
                Dim oHeader As ColumnHeader = oSorting

                ListViewSorter.ClearSort(oList, oSorting)

                Assert.Equal("Name", oHeader.Text)
                Assert.Null(oSorting)
                Assert.Null(oList.ListViewItemSorter)
                ListViewSorter.ClearSort(oList, oSorting)
            End Using
        End Sub

    End Class

End Namespace
