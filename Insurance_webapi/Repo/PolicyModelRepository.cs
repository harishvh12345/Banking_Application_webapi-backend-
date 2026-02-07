using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Insurance_webapi.Repo

{
    public class PolicyModelRepository : IPolicyModelRepository
    {
        private readonly ApplicationDbContext _context;
        public PolicyModelRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PolicyModel?> CreateNewPolicy(PolicyDto policyDTO)
        {
            // Initialize the PolicyModel object
            var policy = new PolicyModel
            {
                UserId = policyDTO.UserId,
                PolicyType = policyDTO.PolicyType,
                InsuranceCategory = policyDTO.InsuranceCategory,
                SumInsured = policyDTO.SumInsured,
                PremiumAmount = 0,
                PolicyCreatedDate = DateTime.Now,
                ExpiryDate = DateTime.Now.AddYears(1),

                Status = "Pending",
            };
            // Generate a unique PolicyNumber
            policy.PolicyNumber = await GenerateUniquePolicyNumber(policyDTO.InsuranceCategory);
            // Set Property or Vehicle details based on InsuranceCategory
            if (policyDTO.InsuranceCategory == InsuranceCategory.Housing)
            {
                policy.PropertyDetails = new PropertyDetails
                {
                    PropertyWorth = policyDTO.PropertyDetails.PropertyWorth,
                    PropertyType = policyDTO.PropertyDetails.PropertyType,
                    Address = policyDTO.PropertyDetails.Address,
                    AreaInSqFt = policyDTO.PropertyDetails.AreaInSqFt,
                    Pincode = policyDTO.PropertyDetails.Pincode,
                    // InsuredAmount = policyDTO.PropertyDetails.InsuredAmount
                };
            }
            else if (policyDTO.InsuranceCategory == InsuranceCategory.Motor)
            {
                policy.VehicleDetails = new VehicleDetails
                {
                    VehicleType = policyDTO.VehicleDetails.VehicleType,
                    RegistrationNumber = policyDTO.VehicleDetails.RegistrationNumber,
                    Manufacturer = policyDTO.VehicleDetails.Manufacturer,
                    Model = policyDTO.VehicleDetails.Model
                    //InsuredAmount = policyDTO.VehicleDetails.InsuredAmount
                };
            }
            // Save the new policy to the database
            _context.policymodel.Add(policy);
            await _context.SaveChangesAsync();

            return policy;
        }

        // Helper method to generate a unique PolicyNumber
        private async Task<string> GenerateUniquePolicyNumber(InsuranceCategory insuranceCategory)
        {
            string prefix = insuranceCategory == InsuranceCategory.Housing ? "POLPOR" : "POLMOR";
            string policyNumber;
            bool exists;
            // Loop until a unique policy number is generated
            do
            {
                policyNumber = prefix + new Random().Next(1000, 9999); // Generate policy number with prefix
                exists = await _context.policymodel.AnyAsync(p => p.PolicyNumber == policyNumber);
            }
            while (exists);
            return policyNumber;
        }

        public async Task<PolicyModel?> DeletePolicy(int id)
        {
            var policy = await _context.policymodel.FindAsync(id);
            if (policy == null)
                return null;
            // _context.policymodel.Remove(policy);
            policy.IsDisables = true;
            await _context.SaveChangesAsync();

            return policy;
        }

        public async Task<PolicyModel?> GetPolicyById(int id)
        {
            return await _context.policymodel
                .Include(p => p.PropertyDetails)
                .Include(p => p.VehicleDetails)
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PolicyModel?> GetPolicyByIdWithClaimsAsync(int id)
        {
            return await _context.policymodel
                .Include(p => p.Claims)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PolicyModel?> GetPolicyByUserId(int id)
        {
            return await _context.policymodel
                .Include(p => p.PropertyDetails)
                .Include(p => p.VehicleDetails)
                .FirstOrDefaultAsync(p => p.UserId == id);
        }

        public async Task<PolicyModel?> UpdatePolicy(int id, PolicyDto policyDTO)
        {
            var policy = await _context.policymodel.Include(u => u.PropertyDetails).Include(u => u.VehicleDetails).FirstOrDefaultAsync(u => u.Id == id);
            if (policy == null)
                return null;
            // Update the fields you want to allow changing
            policy.PolicyType = policyDTO.PolicyType;
            policy.SumInsured = policyDTO.SumInsured;
            policy.PremiumAmount = policyDTO.Premium;
            // Update Property or Vehicle details if necessary
            if (policyDTO.InsuranceCategory == InsuranceCategory.Housing)
            {
                if (policy.PropertyDetails == null)
                    policy.PropertyDetails = new PropertyDetails();
                policy.PropertyDetails.PropertyWorth = policyDTO.PropertyDetails.PropertyWorth;
                policy.PropertyDetails.PropertyType = policyDTO.PropertyDetails.PropertyType;
                policy.PropertyDetails.Address = policyDTO.PropertyDetails.Address;
                policy.PropertyDetails.AreaInSqFt = policyDTO.PropertyDetails.AreaInSqFt;
                policy.PropertyDetails.Pincode = policyDTO.PropertyDetails.Pincode;
            }
            else if (policyDTO.InsuranceCategory == InsuranceCategory.Motor)
            {
                if (policy.VehicleDetails == null)
                    policy.VehicleDetails = new VehicleDetails();
                policy.VehicleDetails.VehicleType = policyDTO.VehicleDetails.VehicleType;
                policy.VehicleDetails.RegistrationNumber = policyDTO.VehicleDetails.RegistrationNumber;
                policy.VehicleDetails.Manufacturer = policyDTO.VehicleDetails.Manufacturer;
                policy.VehicleDetails.Model = policyDTO.VehicleDetails.Model;
            }
            await _context.SaveChangesAsync();

            return policy;
        }
    }
}