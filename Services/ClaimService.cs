using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Services
{
    class ClaimService
    {
        public ObservableCollection<Claim> AllClaims { get; } = new ObservableCollection<Claim>(); // Collection holding ALL claims in the system (across all lecturers).
        public ObservableCollection<Claim> MyClaims { get; } = new ObservableCollection<Claim>();
    }
}

// Collection holding only the current lecturer's claims (for "My Claims" view).
    

        /*private void SeedSampleData()  // method encapsulating sample data... Seeds the service with some dummy claims
                                       // so that the grids show realistic data in Part 1.
        {
            var c1 = new Claim
            {
                LecturerName = "Dr. Alice",
                Description = "Marking moderation session - April",
                Amount = 800.00m,
                Status = "Submitted",
                SupportingDocumentName = "moderation_receipt.pdf"
            };


            var c2 = new Claim
            {
                LecturerName = "Prof. Brian",
                Description = "Guest lecture - Industry trends",
                Amount = 1500.00m,
                Status = "Verified",
                SupportingDocumentName = "invoice.jpg"
            };


            var mine = new Claim
            {
                LecturerName = "Lecturer 1",
                Description = "Extra tutorial sessions",
                Amount = 600.00m,
                Status = "Settled",
                SupportingDocumentName = "tutorial_receipt.pdf"
            };

            // Add the demo claims into the global collection

            AllClaims.Add(c1);
            AllClaims.Add(c2);
            AllClaims.Add(mine);


            MyClaims.Add(mine); //adding "mine" into personal claims list
        }


        public void AddClaim(Claim claim)  //Adds a new claim into both AllClaims and MyClaims collections.In Part 2, this will also connect to a database or backend.

        {
            if (claim == null) return;
            AllClaims.Add(claim);
            MyClaims.Add(claim);
        }


        public void VerifyClaim(Claim claim)  //Marks a claim as Verified (prototype only).Later this will include business validation rules.

        {
            if (claim == null) return;
            claim.Status = "Verified (Prototype)";
        }

        // Marks a claim as Approved (prototype only).
        // Later this will trigger workflows for manager approval.
        public void ApproveClaim(Claim claim)
        {
            if (claim == null) return;
            claim.Status = "Approved (Prototype)";

        }
    }
}
*/