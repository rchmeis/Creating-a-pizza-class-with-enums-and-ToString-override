using System;
using System.Collections.Generic;
using System.Text;

namespace Pizza
{
    public enum PizzaSize
    {
        Small,
        Medium,
        Large
    }

    public class Pizza
    {
        private int _pizzaNo;
        private string _name;
        private double _price;
        PizzaSize _size;

        public Pizza(int pizzaNo, string name, double price, PizzaSize size)
        {
            PizzaSize = size;
            PizzaNo = pizzaNo;
            Name = name;
            Price = price;
        }
        public PizzaSize PizzaSize
        {
            get { return _size; }
            set { _size = value; }
        }
        public int PizzaNo
        {
            get { return _pizzaNo; }
            set { _pizzaNo = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public double Price
        {
            get { return _price; }
            set { _price = value; }
        }

        public override string ToString()
        {
            return $"Pizza No: {PizzaNo}, Name: {Name}, Price: {Price}, Size: {PizzaSize}";
        }
    }
}
