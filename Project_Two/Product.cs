
using System;
using System.Globalization;

namespace Project_Two
{
    class Product
    {
        public string name;
        public double price;
        public int quantity;

        public double ValorTotalEmEstoque()
        {
            return price * quantity;
        }

        public void Add_Product(int quantidade)
        {
            quantity = quantity + quantidade;
        }

        public void Remove_Product (int quantidade)
        {
            quantity = quantity - quantidade;
        }
        public override string ToString()
        {
            return name
                + ",R$ "
                + price.ToString("F2", CultureInfo.InvariantCulture)
                + ", "
                + quantity
                + " unidades, Total: R$ "
                + ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);
        }
        
    }
}



