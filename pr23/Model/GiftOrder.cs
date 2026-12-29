using System;

namespace pr23.Model
{
    public class GiftOrder
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Message { get; set; }
        public string DeliveryAddress { get; set; }
        public DateTime SendAt { get; set; }
        public string Email { get; set; }
        public DateTime SendDate { get { return SendAt.Date; } }
    }
}
