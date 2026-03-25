namespace wprawka1_1.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }

        //tworzymy relacje 1..N , czyli jeden event moze a nawet musi
        //miec wiele ticketow
        public List<Ticket> Tickets { get; set; }
    }
}
