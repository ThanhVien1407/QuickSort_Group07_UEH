using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace QuickSortUEH;

/// <summary>
/// Thực thi bộ kiểm thử đúng đắn toàn diện và Bộ thực nghiệm đối chiếu có kiểm soát
/// (Mục 2.3 Phần B): Thí nghiệm 1 (n = 10.000, đối chiếu 3 kỹ thuật phân hoạch) và
/// Thí nghiệm 2 (n = 10.000, đối chiếu 5 chiến lược chọn chốt).
/// </summary>
public static class BenchmarkRunner
{
    private const int RandomSeed = 202607;

    public static void RunVerificationSuite()
    {
        var allSchemes = new[]
        {
            QuickSortVariants.PartitionScheme.Lomuto,
            QuickSortVariants.PartitionScheme.Hoare,
            QuickSortVariants.PartitionScheme.ThreeWay,
        };
        var allPivots = new[]
        {
            PivotStrategy.First,
            PivotStrategy.Last,
            PivotStrategy.Middle,
            PivotStrategy.Randomized,
            PivotStrategy.MedianOfThree,
        };

        var edgeCases = new List<int[]>
        {
            Array.Empty<int>(),
            new[] { 42 },
            new[] { 1, 2 },
            new[] { 2, 1 },
            new[] { 5, 5 },
            new[] { 4, 4, 4, 4, 4, 4, 4 },
            new[] { 4, 7, 1, 3, 6, 2, 5 },
            new[] { 4, 2, 4, 1, 4, 3, 4 },
            new[] { 1, 2, 3, 4, 5, 6, 7 },
            new[] { 7, 6, 5, 4, 3, 2, 1 },
            BuildRandomIntArray(200, 10, new Random(101)),
            BuildRandomIntArray(2000, 1_000_000, new Random(202)),
            BuildDuplicatesIntArray(1500, 0.80, 4242, new Random(303))
        };

        int testCasesChecked = 0;
        foreach (var scheme in allSchemes)
        {
            foreach (var pivot in allPivots)
            {
                foreach (var src in edgeCases)
                {
                    int[] arr = (int[])src.Clone();
                    int[] expected = (int[])src.Clone();
                    Array.Sort(expected);

                    QuickSortVariants.Sort(arr, scheme, pivot, RandomSeed);
                    if (!arr.AsSpan().SequenceEqual(expected))
                    {
                        throw new InvalidOperationException(
                            $"Test thất bại ở {scheme} + {pivot} trên mảng kích thước {src.Length}!");
                    }
                    testCasesChecked++;
                }
            }
        }

        Console.WriteLine($"[VERIFY OK] Đã kiểm thử thành công {testCasesChecked} kịch bản toàn tổ hợp (3 kỹ thuật phân hoạch x 5 chiến lược chọn chốt x {edgeCases.Count} tập dữ liệu).");
    }

    public static void RunControlledBenchmarks(string resultsDir)
    {
        Directory.CreateDirectory(resultsDir);

        // Chạy toàn bộ Benchmark trên luồng có kích thước ngăn xếp 128 MB để có thể đo trọn vẹn
        // ca suy biến O(n^2) (maxDepth = 10.000) trong Release mà không gây StackOverflowException.
        // Trong báo cáo (Mục 2.3) ghi rõ giới hạn stack mặc định 1 MB của luồng Windows C#/.NET.
        Exception? threadError = null;
        string summaryText = string.Empty;

        var worker = new Thread(() =>
        {
            try
            {
                summaryText = ExecuteBenchmarksCore(resultsDir);
            }
            catch (Exception ex)
            {
                threadError = ex;
            }
        }, maxStackSize: 128 * 1024 * 1024);

        worker.Name = "QuickSortBenchmarkThread_128MB";
        worker.Start();
        worker.Join();

        if (threadError is not null)
        {
            throw new AggregateException("Lỗi khi chạy benchmark trên luồng 128MB stack:", threadError);
        }

        Console.WriteLine(summaryText);
    }

    private static string ExecuteBenchmarksCore(string resultsDir)
    {
        var sb = new StringBuilder();
        sb.AppendLine("====================================================================================");
        sb.AppendLine("PHẦN B: KẾT QUẢ THỰC NGHIỆM ĐỐI CHIẾU CÓ KIỂM SOÁT (.NET RELEASE + STOPWATCH)");
        sb.AppendLine("Quy ước đo: Tắt Console log khi chạy, JIT Warmup, GC.Collect()+WaitForPendingFinalizers(),");
        sb.AppendLine("            lấy Trung vị (Median) qua nhiều lượt trên bản sao giống hệt dữ liệu gốc.");
        sb.AppendLine("            Luồng thực thi: maxStackSize = 128 MB (Stack mặc định Windows C#/.NET là 1 MB).");
        sb.AppendLine("====================================================================================");
        sb.AppendLine();

        // Warmup JIT
        WarmupJit();

        // -------------------------------------------------------------------------
        // THÍ NGHIỆM 1: Tác động của Kỹ thuật Phân hoạch (n = 10.000, cố định chốt Middle)
        // -------------------------------------------------------------------------
        const int nExp1 = 10_000;
        var dataRandom = BuildRandomIntArray(nExp1, 1_000_000, new Random(RandomSeed));
        var dataDup80 = BuildDuplicatesIntArray(nExp1, 0.80, 444_444, new Random(RandomSeed + 1));

        var exp1Rows = new List<Exp1Row>();
        var schemesExp1 = new[]
        {
            QuickSortVariants.PartitionScheme.Lomuto,
            QuickSortVariants.PartitionScheme.Hoare,
            QuickSortVariants.PartitionScheme.ThreeWay
        };

        // Chọn cùng chiến lược chốt Middle cho cả 3 kỹ thuật để đảm bảo công bằng tuyệt đối
        const PivotStrategy fixedPivotExp1 = PivotStrategy.Middle;

        foreach (var (datasetName, baseArr) in new[]
        {
            ("Ngẫu nhiên (Random)", dataRandom),
            ("80% Trùng lặp (80% Duplicates)", dataDup80)
        })
        {
            foreach (var scheme in schemesExp1)
            {
                int runs = (scheme == QuickSortVariants.PartitionScheme.Lomuto && datasetName.Contains("80%")) ? 3 : 5;
                var snap = MeasureIntArray(baseArr, scheme, fixedPivotExp1, runs);
                exp1Rows.Add(new Exp1Row(datasetName, nExp1, scheme.ToVietnameseLabel(), fixedPivotExp1.ToVietnameseLabel(),
                    snap.CompareCount, snap.SwapCount, snap.MaxDepth, snap.ElapsedMs));
            }
        }

        WriteExp1Csv(Path.Combine(resultsDir, "exp1_partition.csv"), exp1Rows);

        sb.AppendLine($"--- THÍ NGHIỆM 1: TÁC ĐỘNG CỦA KỸ THUẬT PHÂN HOẠCH (n = {nExp1:N0}, Chốt cố định = Middle) ---");
        sb.AppendLine($"{"Bộ dữ liệu",-30} | {"Kỹ thuật",-26} | {"So sánh (Cmp)",15} | {"Hoán đổi (Swap)",15} | {"Độ sâu",8} | {"Thời gian (ms)",14}");
        sb.AppendLine(new string('-', 120));
        foreach (var r in exp1Rows)
        {
            sb.AppendLine($"{r.Dataset,-30} | {r.Scheme,-26} | {r.CompareCount,15:N0} | {r.SwapCount,15:N0} | {r.MaxDepth,8:N0} | {r.MedianMs,14:F3}");
        }
        sb.AppendLine();

        // -------------------------------------------------------------------------
        // THÍ NGHIỆM 2: TÁC ĐỘNG CỦA CHIẾN LƯỢC CHỌN CHỐT (n = 10.000, Lomuto, Mảng đã sắp xếp)
        // -------------------------------------------------------------------------
        const int nExp2 = 10_000;
        var sortedAsc = Enumerable.Range(1, nExp2).ToArray();
        var strategiesExp2 = new[]
        {
            PivotStrategy.Last,
            PivotStrategy.First,
            PivotStrategy.Middle,
            PivotStrategy.Randomized,
            PivotStrategy.MedianOfThree
        };

        var exp2Rows = new List<Exp2Row>();
        foreach (var strat in strategiesExp2)
        {
            int runs = (strat is PivotStrategy.Last or PivotStrategy.First) ? 5 : 7;
            var snap = MeasureIntArray(sortedAsc, QuickSortVariants.PartitionScheme.Lomuto, strat, runs);
            exp2Rows.Add(new Exp2Row("Đã sắp xếp tăng dần", nExp2, strat.ToVietnameseLabel(),
                snap.CompareCount, snap.SwapCount, snap.MaxDepth, snap.ElapsedMs));
        }

        WriteExp2Csv(Path.Combine(resultsDir, "exp2_pivot.csv"), exp2Rows);

        sb.AppendLine($"--- THÍ NGHIỆM 2: TÁC ĐỘNG CỦA CHIẾN LƯỢC CHỌN CHỐT (n = {nExp2:N0}, Mảng đã sắp xếp, Lomuto) ---");
        sb.AppendLine($"{"Chiến lược chọn chốt",-28} | {"So sánh (Cmp)",15} | {"Hoán đổi (Swap)",15} | {"MaxDepth",10} | {"Thời gian (ms)",14}");
        sb.AppendLine(new string('-', 95));
        foreach (var r in exp2Rows)
        {
            sb.AppendLine($"{r.PivotStrategy,-28} | {r.CompareCount,15:N0} | {r.SwapCount,15:N0} | {r.MaxDepth,10:N0} | {r.MedianMs,14:F3}");
        }
        sb.AppendLine();

        string summary = sb.ToString();
        File.WriteAllText(Path.Combine(resultsDir, "benchmark_summary.txt"), summary, new UTF8Encoding(false));
        return summary;
    }

    private static void WarmupJit()
    {
        var small = BuildRandomIntArray(512, 1000, new Random(1));
        foreach (var scheme in new[]
        {
            QuickSortVariants.PartitionScheme.Lomuto,
            QuickSortVariants.PartitionScheme.Hoare,
            QuickSortVariants.PartitionScheme.ThreeWay
        })
        {
            foreach (var strat in new[]
            {
                PivotStrategy.First, PivotStrategy.Last, PivotStrategy.Middle,
                PivotStrategy.Randomized, PivotStrategy.MedianOfThree
            })
            {
                QuickSortVariants.Sort((int[])small.Clone(), scheme, strat, RandomSeed);
            }
        }
    }

    private static SortMetricsSnapshot MeasureIntArray(
        int[] template,
        QuickSortVariants.PartitionScheme scheme,
        PivotStrategy pivot,
        int runs)
    {
        var times = new double[runs];
        SortMetricsSnapshot lastSnap = default;

        for (int r = 0; r < runs; r++)
        {
            int[] copy = (int[])template.Clone();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var sw = Stopwatch.StartNew();
            var snap = QuickSortVariants.Sort(copy, scheme, pivot, RandomSeed + r);
            sw.Stop();

            times[r] = sw.Elapsed.TotalMilliseconds;
            lastSnap = snap;
        }

        Array.Sort(times);
        double medianMs = times[runs / 2];
        return new SortMetricsSnapshot(lastSnap.CompareCount, lastSnap.SwapCount, lastSnap.MaxDepth, medianMs);
    }

    private static int[] BuildRandomIntArray(int n, int maxValue, Random rng)
    {
        var arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            arr[i] = rng.Next(1, maxValue + 1);
        }
        return arr;
    }

    private static int[] BuildDuplicatesIntArray(int n, double dupRatio, int dupValue, Random rng)
    {
        int dupCount = (int)(n * dupRatio);
        var arr = new int[n];
        for (int i = 0; i < dupCount; i++)
        {
            arr[i] = dupValue;
        }
        for (int i = dupCount; i < n; i++)
        {
            int val = rng.Next(1, 1_000_000);
            arr[i] = val == dupValue ? val + 1 : val;
        }
        // Xáo trộn đều Fisher-Yates
        for (int i = n - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
        return arr;
    }

    private static void WriteExp1Csv(string path, List<Exp1Row> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Dataset,N,Scheme,PivotStrategy,CompareCount,SwapCount,MaxDepth,MedianMs");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Create(CultureInfo.InvariantCulture,
                $"\"{r.Dataset}\",{r.N},\"{r.Scheme}\",\"{r.PivotStrategy}\",{r.CompareCount},{r.SwapCount},{r.MaxDepth},{r.MedianMs:F4}"));
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
    }

    private static void WriteExp2Csv(string path, List<Exp2Row> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Dataset,N,PivotStrategy,CompareCount,SwapCount,MaxDepth,MedianMs");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Create(CultureInfo.InvariantCulture,
                $"\"{r.Dataset}\",{r.N},\"{r.PivotStrategy}\",{r.CompareCount},{r.SwapCount},{r.MaxDepth},{r.MedianMs:F4}"));
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
    }

    private readonly record struct Exp1Row(string Dataset, int N, string Scheme, string PivotStrategy, long CompareCount, long SwapCount, int MaxDepth, double MedianMs);
    private readonly record struct Exp2Row(string Dataset, int N, string PivotStrategy, long CompareCount, long SwapCount, int MaxDepth, double MedianMs);
}
