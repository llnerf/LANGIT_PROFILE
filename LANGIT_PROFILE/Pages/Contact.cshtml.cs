
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LANGIT_PROFILE.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public ContactForm ContactInput { get; set; } = new ContactForm();

        public string SuccessMessage { get; set; } = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            SuccessMessage = "Your message passed validation!.";

            ModelState.Clear();
            ContactInput = new ContactForm();
        }

        public class ContactForm
        {
            [Required(ErrorMessage = "Please enter your name.")]
            [StringLength(80)]
            public string Name { get; set; } = "";

            [Required(ErrorMessage = "Please enter your email.")]
            [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Please enter a subject.")]
            [StringLength(100)]
            public string Subject { get; set; } = "";

            [Required(ErrorMessage = "Please enter your message.")]
            [StringLength(1000, MinimumLength = 5)]
            public string Message { get; set; } = "";
        }
    }
}
