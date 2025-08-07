
namespace Domain.Entities.Orders
{
    public  class Order
    {
        public Guid Id { get; set; }= Guid.NewGuid();
        public DateTime DateOrderd { get; set; }= DateTime.Now;
        public DateTime DeliveringDate {  get; set; }
        public Guid ProducId {  get; set; }
       public string ClientId {  get; set; }
        public int Quantity {  get; set; }
        public decimal Price { get; set; }
        public decimal TotalAount {  get; set; }
        public string OrderState { get; set; }

    }
}
