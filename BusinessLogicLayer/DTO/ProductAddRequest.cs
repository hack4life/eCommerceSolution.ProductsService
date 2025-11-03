namespace BusinessLogicLayer.DTO
{
    public class ProductAddRequest
    {

        public string? ProductName
        {
            get;
            set;
        }

        public string? Category
        {
            get;
            set;
        }

        public decimal UnitPrice
        {
            get;
            set;
        }

        public int QuantityInStock
        {
            get;
            set;
        }
    }
}
