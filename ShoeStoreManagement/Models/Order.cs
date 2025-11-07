using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStoreManagement.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string OrderItems { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public string ClientName { get; set; }
        public int ReceiveCode { get; set; }
        public string Status { get; set; }
        public string PickupAddress { get; set; } // Для отображения
    }
}
