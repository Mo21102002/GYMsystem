using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMsystem.Bll.ViewModels.Accounts
{
    public class LoginViewModel
    {
        [Required (ErrorMessage ="Email is required !")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "password is required !!")]
        [DataType (DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
