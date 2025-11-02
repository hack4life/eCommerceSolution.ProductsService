namespace BusinessLogicLayer.DTO
{
    public class ProductUpdateRequest
    {
        public Guid ProductID
        {
            get;
            set;
        }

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
