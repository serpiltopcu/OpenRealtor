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
        public const string PdfSender = "PdfSender";
        public const string PdfCoBuyerSender = "PdfCoBuyerSender";
        public const string PdfReceive = "PdfReceive";
        public const string ForgotPassword = "ForgotPassword";
        public const string CompletedPdfSender = "CompletedPdfSender";
        public const string PdfCoBuyerNeedSign = "PdfCoBuyerNeedSign";
    }
}
