using System;

namespace DemoApp
{
    public class OrderForm
    {
        public string BuildLine(string code, string name)
        {
            return code + vbTab + name;
        }

        public string FormatTotal(decimal total)
        {
            return Microsoft.VisualBasic.Compatibility.VB6.Support.Format(total, "#,##0");
        }

        public int Subtotal(string quantityText, int price)
        {
            int quantity = quantityText;
            return quantity * price;
        }
    }
}
