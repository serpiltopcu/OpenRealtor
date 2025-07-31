using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Users.UpdateProfile
{
    public class UpdateProfileCommand : IRequest<DefaultResponse>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        private string _email { get; set; }
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                _email = value.Trim();
            }
        }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
    }
}
