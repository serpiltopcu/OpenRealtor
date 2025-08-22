using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.OfferModel
{
    public class OfferStatusKeyModel
    {
        /// <summary>
      /// first step
      /// </summary>
        public const string WaitingCoBuyerSignature = "WCS";
        /// <summary>
        /// second step: after co-buyer sign it will be update to this status automatically
        /// </summary>
        public const string Received = "RC";
        /// <summary>
        /// third step: admin update to this status
        /// </summary>
        public const string Submitted = "S";
        public const string Accepted = "A";
        public const string AcceptedAsBackup = "AB";
        public const string Rejected = "RJ";
        public const string CounterOffer = "CO";
        public const string Draft = "D";
    }
}
