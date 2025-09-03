using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.HomeSearchPreferences;
using OpenRealtor.Domain.Entities.Offers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.General
{
    public class ReferAFriend
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public string YourName { get; set; }
        public string YourEmail { get; set; }
        public string TheirName { get; set; }
        public string TheirEmail { get; set; }
        public string StatusKey { get; set; }
        public long? CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
