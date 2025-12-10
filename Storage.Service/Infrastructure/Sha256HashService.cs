using System.Security.Cryptography;
using System.Text;
using Storage.Service.Abstractions;

namespace Storage.Service.Infrastructure;

public sealed class Sha256HashService : IHashService
{
    public string ComputeSha256(byte[] data)
    {
        var hash = SHA256.HashData(data);
        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
        {
            sb.Append(b.ToString("x2"));
        }  
        return sb.ToString();
    }
}
