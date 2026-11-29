Option Strict On
Option Explicit On

Imports SmartRestaurantPOS.Models

Namespace Data
    Public Class MenuRepository
        Public Shared ReadOnly VatRate As Decimal = 0.15D ' 15% VAT

        Public Shared Function GetSampleMenu() As List(Of MenuItem)
            Return New List(Of MenuItem) From {
                New MenuItem("M1", "Margherita Pizza", "Pizza", 650D, True),
                New MenuItem("M2", "Pepperoni Pizza", "Pizza", 500D, True),
                New MenuItem("M3", "Caesar Salad", "Salad", 649D, True),
                New MenuItem("M4", "Grilled Chicken Sandwich", "Sandwiches", 799D, True),
                New MenuItem("M5", "French Fries", "Sides", 299D, True),
                New MenuItem("M6", "Chocolate Cake", "Desserts", 449D, True),
                New MenuItem("M7", "Lemonade", "Beverages", 199D, True),
                New MenuItem("M8", "Iced Tea", "Beverages", 179D, True)
            }
        End Function

        Public Shared Function GetDiscountRates() As Dictionary(Of String, Decimal)
            Return New Dictionary(Of String, Decimal) From {
                {"Student", 0.1D}, ' 10% discount
                {"Senior", 0.15D},  ' 15% discount
                {"Employee", 0.2D} ' 20% discount
            }
        End Function
    End Class
End Namespace

