using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.UserLogss;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Users
{
    public class UserDocument : BaseEntity
    {
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public byte[] File { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public string DocumentTypeKey { get; set; }

        public static UserDocumentLog AddLog(UserDocument arg) => new UserDocumentLog()
        {
            UserId = arg.UserId,
            ContentType = arg.ContentType,
            FileName = arg.FileName,
            DocumentTypeKey = arg.DocumentTypeKey,
            CreatedByUserId = arg.CreatedByUserId,
            CreatedDate = arg.CreatedDate,
            DmlDate = arg.DmlDate,
            DmlType = arg.DmlType,
            DmlUserId = arg.DmlUserId,
            File = arg.File,
            IsActive = arg.IsActive,
            LogDate = DateTime.UtcNow,
            UserDocumentId = arg.Id
        };

        public static IEnumerable<UserDocumentLog> AddLog(IEnumerable<UserDocument> args) => args.Select(arg => AddLog(arg));
    }
}
