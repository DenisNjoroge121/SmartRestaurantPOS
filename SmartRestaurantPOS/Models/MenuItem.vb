Option Strict On
Option Explicit On

Namespace Models
    Public Class MenuItem
        Public Property ItemId As String
        Public Property ItemName As String
        Public Property Category As String
        Public Property UnitPrice As Decimal
        Public Property IsAvailable As Boolean

        Public Sub New()
            ItemId = String.Empty
            ItemName = String.Empty
            Category = "General"
            UnitPrice = 0D
            IsAvailable = True
        End Sub

        Public Sub New(itemId As String, itemName As String, category As String, unitPrice As Decimal, isAvailable As Boolean)
            Me.ItemId = itemId
            Me.ItemName = itemName
            Me.Category = category
            Me.UnitPrice = unitPrice
            Me.IsAvailable = isAvailable
        End Sub

        Public Overrides Function ToString() As String
            Return $"MenuItem: {ItemName} ({ItemId}) - ${UnitPrice:F2}"
        End Function

    End Class
End Namespace

