using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Models
{
    class Claim
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime DateSubmitted { get; set; } = DateTime.Now;
        public string LecturerName { get; set; } = "Lecturer 1"; // prototype default
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Submitted";
        public string SupportingDocumentName { get; set; }

    }
}
