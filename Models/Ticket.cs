namespace wprawka1_1.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public float price { get; set; }


        //powiazanie 1..N z eventem
        public int EventID { get; set; } //klucz obcy
        //powiazanie wiele do wielu bo 1 user->wiele ticketow i 1 ticket z wieloma userami 
        public List<TicketUser> TicketUsers { get; set; }
    }
}
