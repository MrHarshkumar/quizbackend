using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Quiz.DTO
{
    public class OrderDto
{
    public int Amount { get; set; }
    public int AmountDue { get; set; }
    public int AmountPaid { get; set; }
    public int Attempts { get; set; }
    public long CreatedAt { get; set; }
    public string Currency { get; set; }
    public string Entity { get; set; }
    public string Id { get; set; }
    public List<string> Notes { get; set; }
    public object OfferId { get; set; }
    public string Receipt { get; set; }
    public string Status { get; set; }
}

}