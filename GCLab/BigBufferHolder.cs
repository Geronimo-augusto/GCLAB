namespace GCLab;

// =====================================================
// 2) LOH + cache estático sem política de expiração
// =====================================================
static class BigBufferHolder
{
    public static byte[] Run()
    {
        // Retornado para 200KB para forçar alocação no LOH[cite: 9]
        var data = new byte[200_000];
        GlobalCache.Add(data);
        return data;
    }
}
