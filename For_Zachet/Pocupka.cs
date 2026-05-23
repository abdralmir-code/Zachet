using System;
namespace For_Zachet
{
 public class Pocupka
    {
        public string name { get; set; }
        private decimal price { get; set; }
        public decimal Price
        {
            get
            {
                return price;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Цена не может быть отрицательной");
                }
                else
                {
                    price = value;
                }
            }
        }
        public DateTime time { get; set; }
        public Category Category { get; set; }
        public Checkbox Checkbox { get; set; }
    } 
}
