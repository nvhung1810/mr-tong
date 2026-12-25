using System;

namespace DemoApp
{
    public class CustomerForm
    {
        public string BuildHeader(string title)
        {
            return title + vbCrLf;
        }

        public int NameLength(string customerName)
        {
            return customerName.Len;
        }
    }
}
