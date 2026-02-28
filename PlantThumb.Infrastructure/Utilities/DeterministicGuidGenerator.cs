using System.Security.Cryptography;
using System.Text;

namespace PlantThumb.Infrastructure.Utilities;

public static class DeterministicGuidGenerator
{
    public static Guid Create(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        var guidBytes = new byte[16];
        Array.Copy(bytes, guidBytes, guidBytes.Length);

        return new Guid(guidBytes);
    }
}
