using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.OfferModel
{
    public  class OfferStatusKeyModel
    {
        public const string Submitted = "S";
        public const string Accepted = "A";
        public const string Rejected = "R";
        public const string CounterOffer = "CO";
        public const string Draft = "D";
    }
}
