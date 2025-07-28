using FirebaseAdmin.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Helper;

public static class FirebaseAuthService
{
    public static async Task<string> VerifyTokenAsync(string firebaseToken)
    {
        try
        {
            var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(firebaseToken);
            string uid = decodedToken.Uid;
            return uid; // UID = Firebase kullanıcı kimliği
        }
        catch (Exception ex)
        {
            // Token geçersiz
            throw new UnauthorizedAccessException("Invalid token", ex);
        }
    }
}
