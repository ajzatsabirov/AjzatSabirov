using System;
using System.IO;
using System.Threading.Tasks;

namespace ControlWork;

internal static class NetworkUtils
{
    public static async Task ReadExactAsync(Stream stream, byte[] buffer)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            int n = await stream.ReadAsync(buffer.AsMemory(offset));
            if (n == 0)
                throw new Exception("Соединение закрыто раньше чем получены все байты");
            offset += n;
        }
    }
}