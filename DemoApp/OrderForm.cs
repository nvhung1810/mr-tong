using System;
using System.Globalization;

namespace DemoApp
{
    public class OrderForm
    {
        public string BuildLine(string code, string name)
        {
            return code + "\t" + name;
        }

        public string FormatTotal(decimal total)
        {
            return total.ToString("#,##0", CultureInfo.InvariantCulture);
        }

        public int Subtotal(string quantityText, int price)
        {
            int quantity = int.Parse(quantityText);
            return quantity * price;
        }
    }
}
