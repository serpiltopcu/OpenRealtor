using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.ReferAFriend
{
    public class GetReferAFriendDto
    {
        public long Id { get; set; }
        public string YourName { get; set; }
        public string YourEmail { get; set; }
        public string TheirName { get; set; }
        public string TheirEmail { get; set; }
        public string StatusKey { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
