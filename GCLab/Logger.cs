using System.Text;

namespace GCLab;

// ===================================
// 5) Recurso externo sem Dispose
// ===================================
class Logger : IDisposable
{
    private readonly StreamWriter _writer;
    public Logger(string path)
    {
        _writer = new StreamWriter(path, append: true, Encoding.UTF8);
    }

    public void WriteLines(int count)
    {
        //StringBuilder sb = new StringBuilder();
        for (int i = 0; i < count; i++)
            _writer.WriteLine($"linha {i}");
        //    sb.AppendLine($"linha {i}");
        //_writer.WriteLine(sb.ToString());
    }

    public void Dispose()
    {
        _writer?.Dispose();
        GC.SuppressFinalize(this); // Quebra o vínculo com o finalizador
    }

    ~Logger()
    {
        Console.WriteLine("~Logger finalizer chamado (não dependa disso)");
    }
}