using System;

namespace DemoApp
{
    public class CustomerForm
    {
        public string BuildHeader(string title)
        {
            return title + Environment.NewLine;
        }

        public int NameLength(string customerName)
        {
            return customerName.Length;
        }
    }
}
