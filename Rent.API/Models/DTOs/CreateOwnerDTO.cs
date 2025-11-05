
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Rent.API.Models.DTOs
{
    public class CreateOwnerDTO
    {
        [Required]
        public required string CompanyName { get; set; }
        [Required]
        public required string PhoneNumber { get; set; }
        public required string Document { get; set; }

        public required CreateUserDTO User { get; set; }
        public required CreateAddressDTO Address { get; set; }

        public bool IsValid()
        {
            if(string.IsNullOrWhiteSpace(CompanyName))
            {
                return false;
            }

            if(string.IsNullOrWhiteSpace(PhoneNumber)) 
            {
                return false; 
            }

            if(string.IsNullOrWhiteSpace(Document))
            {
                return false;
            }

            if (!IsPhoneNumberValid(PhoneNumber))
            {
                return false;
            }

            if(!IsDocumentValid(Document))
            {
                return false;
            }

            if (!User.IsValid())
            {
                return false;
            }

            // TODO: implementar depois

            //if(!Address.IsValid())
            //{
            //    return false;
            //}

            return true;
        }

        public Owner ToEntity()
        {
            return new Owner
            {
                CompanyName = CompanyName,
                PhoneNumber = PhoneNumber,
                Document = Document,
                User = new User
                {
                    Document = User.Document,
                    Email = User.Email,
                    FullName = User.FullName,
                    PhoneNumber = User.PhoneNumber,
                },
                Address = new Address
                {
                    AddressLine1 = Address.AddressLine1,
                    AddressLine2 = Address.AddressLine2,
                    Country = Address.Country,
                    PostalCode = Address.PostalCode,
                    State = Address.State,
                    City = Address.City
                }
            };
        }

        private bool IsPhoneNumberValid(string phoneNumber)
        {
            var pattern = @"^\+[1-9]{1}[0-9]{3,14}$";

            phoneNumber = phoneNumber.Replace(" ", "");
            phoneNumber = phoneNumber.Replace("-", "");
            
            var isValid = Regex.IsMatch(phoneNumber, pattern);

            return isValid;
        }

        private bool IsDocumentValid(string document)
        {
            var pattern = @"(^\d{3}\.\d{3}\.\d{3}\-\d{2}$)|(^\d{2}\.\d{3}\.\d{3}\/\d{4}\-\d{2}$)";

            document = document.Replace(" ", "");

            var isValid = Regex.IsMatch(document, pattern);

            return isValid;
        }
    }
}
