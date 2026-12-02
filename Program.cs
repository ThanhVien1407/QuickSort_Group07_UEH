using System;
using System.IO;
using System.Text;

namespace QuickSortUEH;

public static class Program
{
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string mode = args.Length > 0 ? args[0].ToLowerInvariant() : "--all";

        // Xác định thư mục gốc dự án để lưu results/ sạch sẽ dù chạy từ bất kỳ CWD nào
        string projectRoot = ResolveProjectRoot();
        string resultsDir = Path.Combine(projectRoot, "results");
        Directory.CreateDirectory(resultsDir);

        if (mode is "--test" or "--all")
        {
            BenchmarkRunner.RunVerificationSuite();
        }

        if (mode is "--trace" or "--all")
        {
            string traceText = StepTracer.GenerateAllTraces();
            Console.WriteLine(traceText);
            File.WriteAllText(Path.Combine(resultsDir, "trace_output.txt"), traceText, new UTF8Encoding(false));
            Console.WriteLine($"[INFO] Đã lưu log trace chi tiết vào: {Path.Combine(resultsDir, "trace_output.txt")}");
            Console.WriteLine();
        }

        if (mode is "--bench" or "--all")
        {
            BenchmarkRunner.RunControlledBenchmarks(resultsDir);
            Console.WriteLine($"[INFO] Đã xuất toàn bộ số liệu thực nghiệm (.csv, .txt) vào: {resultsDir}");
        }

        return 0;
    }

    private static string ResolveProjectRoot()
    {
        string current = AppContext.BaseDirectory;
        DirectoryInfo? dir = new DirectoryInfo(current);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "src")) &&
                Directory.Exists(Path.Combine(dir.FullName, "src", "QuickSortUEH")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        return Directory.GetCurrentDirectory();
    }
}
