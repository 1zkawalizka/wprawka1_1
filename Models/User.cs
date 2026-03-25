using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace wprawka1_1.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Telefon { get; set; }

        //relacja wiele do wielu poniewaz 1 user moze miec wiele ticketow , a 1 tiket do wielu userow np rodziny 
        //a przez tabele tickeuser mozemy znalezc wszystie bilety usera 
        public List<TicketUser> TicketUsers { get; set; }
    }
}