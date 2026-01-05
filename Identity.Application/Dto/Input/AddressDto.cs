using System;
using System.ComponentModel.DataAnnotations;

namespace Identity.Application.Dto.Input
{
    public class AddressDto
    {
        [Display(Name = "Country", Description = "Country name of the address")]
        public required string Country { get; set; }

        [Display(Name = "Administrative Area", Description = "State, province or region")]
        public string? AdministrativeArea { get; set; }

        [Display(Name = "Sub Administrative Area", Description = "County or district")]
        public string? SubAdministrativeArea { get; set; }

        [Display(Name = "Locality", Description = "City or municipality")]
        public string? Locality { get; set; }

        [Display(Name = "Sub Locality", Description = "Neighborhood or urban area")]
        public string? SubLocality { get; set; }

        [Display(Name = "Postal Code", Description = "Postal code or ZIP code")]
        public string? PostalCode { get; set; }

        [Display(Name = "Thoroughfare", Description = "Street or road name")]
        public string? Thoroughfare { get; set; }

        [Display(Name = "Premise", Description = "Building number, block or unit")]
        public string? Premise { get; set; }

        [Display(Name = "Sub Premise", Description = "Complement or additional unit information")]
        public string? SubPremise { get; set; }

        [Display(Name = "Formatted Address", Description = "Pre-formatted complete address")]
        public string? Formatted { get; set; }
    }
}
