namespace GCLab;

class LeakySubscriber : IDisposable
{
    // CORREÇÃO: Usar WeakReference para o cache estático não prender o objeto[cite: 9]
    private static readonly List<WeakReference<LeakySubscriber>> _registry = new();
    private Publisher _publisher;

    public LeakySubscriber(Publisher publisher)
    {
        _publisher = publisher;
        _publisher.OnSomething += Handle;
        _registry.Add(new WeakReference<LeakySubscriber>(this));
    }

    private void Handle() { /* noop */ }

    public void Dispose() 
    { 
        _publisher.OnSomething -= Handle;
        GC.SuppressFinalize(this);
    }

}