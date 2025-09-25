using System.ComponentModel.DataAnnotations;

namespace OETWebApp.Models
{
    public class QRCodeModel
    {
        [Display(Name = "Enter QRCode Text")]
        public string QRCodeText { get; set; }
    }
}
