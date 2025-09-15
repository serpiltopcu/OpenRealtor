using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.General
{
    public static class EmailTypeModel
    {
        public const string ConfirmEmail= "ConfirmEmail";
        public const string Otp = "Otp";
        public const string ReceivedBuyer = "ReceivedBuyer";
        public const string PdfReceive = "PdfReceive";
        public const string WaitingCoBuyerSignReceivedBuyer = "WaitingCoBuyerSign-ReceivedBuyer";
        public const string ForgotPassword = "ForgotPassword";
        public const string CompletedPdfSender = "CompletedPdfSender";
        public const string PdfCoBuyerNeedSign = "PdfCoBuyerNeedSign";
        public const string PdfBuyerNeedSign = "PdfBuyerNeedSign";
    }
}
