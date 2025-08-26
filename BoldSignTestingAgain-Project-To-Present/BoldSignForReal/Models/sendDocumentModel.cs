using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
namespace BoldSignForReal.Models
{
    public class SendFields
    {

        [Required(ErrorMessage = "Please enter signer name.")]
        [Display(Name = "Signer's name")]
        public string? signerName { get; set; }

        [Required(ErrorMessage = "Please enter signer email.")]
        [Display(Name = "Signer's email")]
        public string? signerEmail { get; set; }

        [Required(ErrorMessage = "Please enter document name")]
        [Display(Name = "Document name")]
        public string? signerDocument { get; set; }

        [Required(ErrorMessage = "Enter Document Title")]
        [Display(Name = "example.pdf")]
        public string? DocumentTitle { get; set; }

        [Required(ErrorMessage = "Enter message subject")]
        public string? MessageSubject { get; set; }

        [Required(ErrorMessage = "Enter message for signer")]
        [Display(Name = "Enter message for Signer")]
        public string? DocumentMessage{ get; set; }
    }
}
