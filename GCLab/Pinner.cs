using System.Runtime.InteropServices;

namespace GCLab;

// ===================================
// 3) Pinned buffer mantido por muito tempo
// ===================================
class Pinner : IDisposable // Implementação explícita
{
    private GCHandle _handle;
    public byte[] PinLongTime()
    {
        var data = new byte[256];
        _handle = GCHandle.Alloc(data, GCHandleType.Pinned);
        return data;
    }

    public void Dispose()
    {
        if (_handle.IsAllocated)
            _handle.Free(); // Libera o bloco fixado[cite: 9]

        GC.SuppressFinalize(this);
    }
}