using SocialCreditNetworkCommonNuget.Entity;
using SocialCreditNetworkCommonNuget.src.Entity.CustomerEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SocialCreditNetwork.Entity.Entity
{
    public class Customer : IBaseEntity
    {
        public int CustomerId { get; set; }
        public string TckNo { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public List<PhoneNumber> PhoneNumber { get; set; }
        public List<Address> Address { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public int AuthenticationStatus { get; set; }
        public int AccountStatus { get; set; }
        public int AccountType { get; set; }
        public long Credit { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? UpdatedUserId { get; set; }
        public bool? IsActive { get; set; }
    }
}
