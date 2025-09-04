using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.OfferModel
{
    public class OfferContingencyParameterTypeKeyModel
    {
        public const string FromDate = "FromDate";
        public const string ToDate = "ToDate";
        public const string Address = "Address";
        public const string IsDefectAllowance = "IsDefectAllowance";
        public const string DefectAllowance = "DefectAllowance";
    }

    public class ContingencyOtherDataTypeKeyModel
    {
        public const string InitialDeposit = "InitialDeposit";
        public const string OfferValidityDate = "OfferValidityDate";
        public const string PS = "PS";
        public const string AdditionalDeposit = "AdditionalDeposit";
        public const string SecureHomeownersInsurance = "SecureHomeownersInsurance";
        public const string FinalWalkthrough = "FinalWalkthrough";
        public const string ClosingDate = "ClosingDate";
    }
}
