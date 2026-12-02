using System;
using System.Text;

namespace QuickSortUEH;

/// <summary>
/// Tạo log trace từng bước (Mục 2.3 Phần A), khớp 100% bảng minh họa bằng tay
/// ở Mục 1.3 và Mục 1.4, đồng thời đối chiếu chéo tự động với QuickSortVariants.
/// </summary>
public static class StepTracer
{
    public static string GenerateAllTraces()
    {
        var sb = new StringBuilder();
        sb.AppendLine("====================================================================================");
        sb.AppendLine("PHẦN A: XUẤT KẾT QUẢ TỪNG BƯỚC THUẬT TOÁN QUICK SORT (TRACE TRÊN MẢNG MẪU n = 7)");
        sb.AppendLine("Nhóm 07 - UEH - Mã LHP: 26C1INF50900702 | Khớp 100% với ví dụ tính tay Mục 1.3 & 1.4");
        sb.AppendLine("====================================================================================");
        sb.AppendLine();

        // 1A. Lomuto trên [4, 7, 1, 3, 6, 2, 5]
        TraceLomutoSample(sb, new[] { 4, 7, 1, 3, 6, 2, 5 },
            "MINH HỌA 1A: LOMUTO PARTITION (pivot = A[hi]) TRÊN [4, 7, 1, 3, 6, 2, 5]");

        // 1B. Hoare trên [4, 7, 1, 3, 6, 2, 5]
        TraceHoareSample(sb, new[] { 4, 7, 1, 3, 6, 2, 5 },
            "MINH HỌA 1B: HOARE PARTITION (CLRS Prob. 7-1, pivot = A[lo]) TRÊN [4, 7, 1, 3, 6, 2, 5]");

        // 2. 3-Way trên [4, 2, 4, 1, 4, 3, 4]
        TraceThreeWaySample(sb, new[] { 4, 2, 4, 1, 4, 3, 4 },
            "MINH HỌA 2: 3-WAY PARTITION (DUTCH NATIONAL FLAG, pivot = A[lo]) TRÊN [4, 2, 4, 1, 4, 3, 4]");

        // 3. Tình huống mở rộng: Toàn số 4 [4, 4, 4, 4, 4, 4, 4]
        sb.AppendLine("------------------------------------------------------------------------------------");
        sb.AppendLine("MINH HỌA 3 (MỞ RỘNG): MẢNG TOÀN KHÓA BẰNG NHAU [4, 4, 4, 4, 4, 4, 4]");
        sb.AppendLine("------------------------------------------------------------------------------------");
        TraceThreeWaySample(sb, new[] { 4, 4, 4, 4, 4, 4, 4 },
            "  3A. 3-Way Partition hoàn tất trong đúng 1 lượt quét Theta(n):");
        TraceLomutoSummaryOnly(sb, new[] { 4, 4, 4, 4, 4, 4, 4 },
            "  3B. Đối chiếu Lomuto Partition (điều kiện <= pivot) bị suy biến Theta(n^2):");

        // 4. Đối chiếu Best Case vs Worst Case (Mục 1.4 - Cây Lomuto n=7 & Bảng đủ 3 phân hoạch)
        sb.AppendLine("------------------------------------------------------------------------------------");
        sb.AppendLine("MINH HỌA 4 (MỤC 1.4): BEST CASE vs. WORST CASE (CÂY LOMUTO n=7 & ĐỦ 3 PHÂN HOẠCH)");
        sb.AppendLine("------------------------------------------------------------------------------------");
        TraceLomutoFullTree(sb, new[] { 1, 3, 2, 6, 5, 7, 4 },
            "  4A. Cây đệ quy Lomuto (chốt cuối) — Best Case: [1, 3, 2, 6, 5, 7, 4] (chia 3|3 -> 1|1):");
        TraceLomutoFullTree(sb, new[] { 1, 2, 3, 4, 5, 6, 7 },
            "  4B. Cây đệ quy Lomuto (chốt cuối) — Worst Case: [1, 2, 3, 4, 5, 6, 7] (chia 6|0 -> 5|0...):");
        TraceBestWorstAllThreeSchemes(sb);

        return sb.ToString();
    }

    private static void TraceLomutoSample(StringBuilder sb, int[] input, string title)
    {
        sb.AppendLine("------------------------------------------------------------------------------------");
        sb.AppendLine(title);
        sb.AppendLine("------------------------------------------------------------------------------------");

        int[] a = (int[])input.Clone();
        var metrics = new SortMetrics();
        sb.AppendLine($"Mảng ban đầu: [{string.Join(", ", a)}]");
        sb.AppendLine("Lượt phân hoạch đầu tiên [lo=0, hi=6], pivot = A[6] = 5, i = -1:");

        int lo = 0, hi = a.Length - 1;
        int pivot = a[hi];
        int i = lo - 1;
        for (int j = lo; j < hi; j++)
        {
            bool le = metrics.Compare(a[j], pivot) <= 0;
            string action;
            if (le)
            {
                i++;
                if (i != j)
                {
                    metrics.Swap(a, i, j);
                    action = $"A[{j}]={pivotOrVal(a, i)} <= {pivot} -> i={i}, Swap(A[{i}], A[{j}])";
                }
                else
                {
                    action = $"A[{j}]={a[j]} <= {pivot} -> i={i}, i==j (0 swap thực sự)";
                }
            }
            else
            {
                action = $"A[{j}]={a[j]} > {pivot} -> giữ nguyên";
            }
            sb.AppendLine($"  j={j} | {action,-44} | Mảng: [{string.Join(", ", a)}]");
        }

        metrics.Swap(a, i + 1, hi);
        int q = i + 1;
        sb.AppendLine($"  Cuối lượt: Swap(A[{i + 1}], A[{hi}]) (đưa chốt {pivot} về vị trí q={q})");
        sb.AppendLine($"  => Mảng sau Partition đầu: [{FormatWithHighlight(a, q, q)}]");
        sb.AppendLine($"  => Giá trị trả về: q = {q} | Vùng <= pivot: [{lo}..{q - 1}] | Vùng > pivot: [{q + 1}..{hi}]");
        sb.AppendLine($"  => Chỉ số sau lượt đầu: compareCount = {metrics.CompareCount}, swapCount = {metrics.SwapCount}");
        sb.AppendLine();

        // Tiếp tục chạy toàn bộ đệ quy từ trạng thái đầy đủ
        int[] full = (int[])input.Clone();
        var fullMetrics = new SortMetrics();
        sb.AppendLine("Diễn tiến toàn cây đệ quy Lomuto:");
        TraceLomutoRec(sb, full, 0, full.Length - 1, fullMetrics, 1);

        var expected = QuickSortVariants.Sort((int[])input.Clone(), QuickSortVariants.PartitionScheme.Lomuto, PivotStrategy.Last);
        AssertMetricsMatch(fullMetrics, expected, full, "TraceLomutoSample");

        sb.AppendLine($"  Kết quả cuối cùng: [{string.Join(", ", full)}]");
        sb.AppendLine($"  Tổng kết toàn thuật toán: compareCount={expected.CompareCount}, swapCount={expected.SwapCount}, maxDepth={expected.MaxDepth}");
        sb.AppendLine();
    }

    private static string pivotOrVal(int[] a, int idx) => a[idx].ToString();

    private static void TraceLomutoRec(StringBuilder sb, int[] a, int lo, int hi, SortMetrics metrics, int depth)
    {
        if (lo > hi)
        {
            return;
        }

        metrics.RecordDepth(depth);
        if (lo == hi)
        {
            sb.AppendLine($"  [Depth {depth}] Đoạn [{lo}..{hi}] chỉ 1 phần tử ({a[lo]}) -> dừng");
            return;
        }

        int pivot = a[hi];
        int i = lo - 1;
        for (int j = lo; j < hi; j++)
        {
            if (metrics.Compare(a[j], pivot) <= 0)
            {
                i++;
                metrics.Swap(a, i, j);
            }
        }
        metrics.Swap(a, i + 1, hi);
        int q = i + 1;
        sb.AppendLine($"  [Depth {depth}] Lomuto([{lo}..{hi}], pivot={pivot}) -> q={q} | Mảng: [{FormatRange(a, lo, hi)}] | Gọi [{lo}..{q - 1}] & [{q + 1}..{hi}]");

        TraceLomutoRec(sb, a, lo, q - 1, metrics, depth + 1);
        TraceLomutoRec(sb, a, q + 1, hi, metrics, depth + 1);
    }

    private static void TraceHoareSample(StringBuilder sb, int[] input, string title)
    {
        sb.AppendLine("------------------------------------------------------------------------------------");
        sb.AppendLine(title);
        sb.AppendLine("------------------------------------------------------------------------------------");

        int[] a = (int[])input.Clone();
        var metrics = new SortMetrics();
        sb.AppendLine($"Mảng ban đầu: [{string.Join(", ", a)}]");
        sb.AppendLine("Lượt phân hoạch đầu tiên [lo=0, hi=6], pivot = A[0] = 4, i = -1, j = 7:");

        int lo = 0, hi = a.Length - 1;
        int pivot = a[lo];
        int i = lo - 1, j = hi + 1;
        int step = 0;

        while (true)
        {
            step++;
            do
            {
                j--;
            } while (metrics.Compare(a[j], pivot) > 0);

            do
            {
                i++;
            } while (metrics.Compare(a[i], pivot) < 0);

            if (i < j)
            {
                metrics.Swap(a, i, j);
                sb.AppendLine($"  Bước {step}: j dừng tại {j} (A[{j}]<={pivot}), i dừng tại {i} (A[{i}]>={pivot}) -> Swap(A[{i}], A[{j}]) | Mảng: [{string.Join(", ", a)}]");
            }
            else
            {
                sb.AppendLine($"  Bước {step}: j dừng tại {j}, i dừng tại {i} -> i >= j nên DỪNG, trả về ranh giới j = {j}");
                break;
            }
        }

        int pivotPos = Array.IndexOf(a, pivot);
        sb.AppendLine($"  => Mảng sau Partition đầu: [{string.Join(", ", a)}]");
        sb.AppendLine($"  => Ranh giới trả về j = {j} | Hai đoạn đệ quy: [{lo}..{j}] và [{j + 1}..{hi}]");
        sb.AppendLine($"  => Lưu ý vị trí chốt: Giá trị {pivot} đang nằm ở chỉ số {pivotPos} (thuộc đoạn phải [{j + 1}..{hi}], KHÔNG cố định tại j={j})");
        sb.AppendLine($"  => Chỉ số sau lượt đầu: compareCount = {metrics.CompareCount}, swapCount = {metrics.SwapCount} (ít hơn Lomuto cả vì cơ chế 2 con trỏ lẫn vì chọn pivot = 4)");
        sb.AppendLine();

        // Chạy toàn cây đệ quy Hoare
        int[] full = (int[])input.Clone();
        var fullMetrics = new SortMetrics();
        sb.AppendLine("Diễn tiến toàn cây đệ quy Hoare (CLRS):");
        TraceHoareRec(sb, full, 0, full.Length - 1, fullMetrics, 1);

        var expected = QuickSortVariants.Sort((int[])input.Clone(), QuickSortVariants.PartitionScheme.Hoare, PivotStrategy.First);
        AssertMetricsMatch(fullMetrics, expected, full, "TraceHoareSample");

        sb.AppendLine($"  Kết quả cuối cùng: [{string.Join(", ", full)}]");
        sb.AppendLine($"  Tổng kết toàn thuật toán: compareCount={expected.CompareCount}, swapCount={expected.SwapCount}, maxDepth={expected.MaxDepth}");
        sb.AppendLine();
    }

    private static void TraceHoareRec(StringBuilder sb, int[] a, int lo, int hi, SortMetrics metrics, int depth)
    {
        if (lo > hi)
        {
            return;
        }

        metrics.RecordDepth(depth);
        if (lo == hi)
        {
            sb.AppendLine($"  [Depth {depth}] Đoạn [{lo}..{hi}] chỉ 1 phần tử ({a[lo]}) -> dừng");
            return;
        }

        int pivot = a[lo];
        int i = lo - 1, j = hi + 1;
        while (true)
        {
            do { j--; } while (metrics.Compare(a[j], pivot) > 0);
            do { i++; } while (metrics.Compare(a[i], pivot) < 0);
            if (i < j)
            {
                metrics.Swap(a, i, j);
            }
            else
            {
                break;
            }
        }

        sb.AppendLine($"  [Depth {depth}] Hoare([{lo}..{hi}], pivot={pivot}) -> j={j} | Mảng: [{FormatRange(a, lo, hi)}] | Gọi [{lo}..{j}] & [{j + 1}..{hi}]");
        TraceHoareRec(sb, a, lo, j, metrics, depth + 1);
        TraceHoareRec(sb, a, j + 1, hi, metrics, depth + 1);
    }

    private static void TraceThreeWaySample(StringBuilder sb, int[] input, string title)
    {
        sb.AppendLine(title);
        int[] a = (int[])input.Clone();
        var metrics = new SortMetrics();
        sb.AppendLine($"  Mảng ban đầu: [{string.Join(", ", a)}]");

        int lo = 0, hi = a.Length - 1;
        int lt = lo, gt = hi, i = lo + 1, pivot = a[lo];
        sb.AppendLine($"  Khởi tạo: pivot = A[0] = {pivot}, lt = {lt}, i = {i}, gt = {gt}");

        while (i <= gt)
        {
            int curVal = a[i];
            int cmp = metrics.Compare(curVal, pivot);
            string desc;
            if (cmp < 0)
            {
                metrics.Swap(a, lt, i);
                desc = $"A[{i}]={curVal} < {pivot}: Swap(lt={lt}, i={i}), lt->{lt + 1}, i->{i + 1}";
                lt++;
                i++;
            }
            else if (cmp > 0)
            {
                metrics.Swap(a, i, gt);
                desc = $"A[{i}]={curVal} > {pivot}: Swap(i={i}, gt={gt}), gt->{gt - 1}";
                gt--;
            }
            else
            {
                desc = $"A[{i}]={curVal} == {pivot}: giữ nguyên, i->{i + 1}";
                i++;
            }
            sb.AppendLine($"    {desc,-54} | Mảng: [{string.Join(", ", a)}] (lt={lt}, i={i}, gt={gt})");
        }

        sb.AppendLine($"  => Kết thúc lượt 1: Vùng bằng chốt [lt..gt] = [{lt}..{gt}] (đã cố định toàn bộ {gt - lt + 1} phần tử = {pivot})");
        sb.AppendLine($"  => Hai khoảng đệ quy tiếp theo: [{lo}..{lt - 1}] và [{gt + 1}..{hi}]" +
                      (lo > lt - 1 && gt + 1 > hi ? " (cả hai đều RỖNG -> kết thúc ngay!)" : ""));

        int[] full = (int[])input.Clone();
        var expected = QuickSortVariants.Sort(full, QuickSortVariants.PartitionScheme.ThreeWay, PivotStrategy.First);
        sb.AppendLine($"  => Kết quả sau sắp xếp hoàn chỉnh: [{string.Join(", ", full)}]");
        sb.AppendLine($"  => Tổng kết toàn thuật toán: compareCount={expected.CompareCount}, swapCount={expected.SwapCount}, maxDepth={expected.MaxDepth}");
        sb.AppendLine();
    }

    private static void TraceLomutoSummaryOnly(StringBuilder sb, int[] input, string title)
    {
        sb.AppendLine(title);
        int[] full = (int[])input.Clone();
        var m = new SortMetrics();
        TraceLomutoRec(sb, full, 0, full.Length - 1, m, 1);
        var expected = QuickSortVariants.Sort((int[])input.Clone(), QuickSortVariants.PartitionScheme.Lomuto, PivotStrategy.Last);
        AssertMetricsMatch(m, expected, full, "TraceLomutoAllEqual");
        sb.AppendLine($"  => Tổng kết Lomuto trên mảng toàn số 4: compareCount={expected.CompareCount} (= n(n-1)/2 = 21), swapCount={expected.SwapCount}, maxDepth={expected.MaxDepth} (= n = 7)");
        sb.AppendLine();
    }

    private static void TraceLomutoFullTree(StringBuilder sb, int[] input, string title)
    {
        sb.AppendLine(title);
        int[] full = (int[])input.Clone();
        var m = new SortMetrics();
        TraceLomutoRec(sb, full, 0, full.Length - 1, m, 1);
        var expected = QuickSortVariants.Sort((int[])input.Clone(), QuickSortVariants.PartitionScheme.Lomuto, PivotStrategy.Last);
        AssertMetricsMatch(m, expected, full, title);
        sb.AppendLine($"  => Kết quả: [{string.Join(", ", full)}] | compareCount={expected.CompareCount}, swapCount={expected.SwapCount}, maxDepth={expected.MaxDepth}");
        sb.AppendLine();
    }

    private static void TraceBestWorstAllThreeSchemes(StringBuilder sb)
    {
        sb.AppendLine("  4C. Đối chiếu Best Case & Worst Case trên n = 7 cho cả 3 kỹ thuật phân hoạch:");
        sb.AppendLine($"  {"Phân hoạch & Kịch bản",-44} | {"Mảng đầu vào (n=7)",-23} | {"Cmp",4} | {"Swap",4} | {"Depth",5} | {"Cấp độ"}");
        sb.AppendLine("  " + new string('-', 104));

        var cases = new (string Label, QuickSortVariants.PartitionScheme Scheme, PivotStrategy Pivot, int[] Input, string Complexity)[]
        {
            ("Lomuto (Last)  - Best (khóa phân biệt)", QuickSortVariants.PartitionScheme.Lomuto, PivotStrategy.Last, new[] { 1, 3, 2, 6, 5, 7, 4 }, "Theta(n log n)"),
            ("Lomuto (Last)  - Worst (đã sắp xếp)", QuickSortVariants.PartitionScheme.Lomuto, PivotStrategy.Last, new[] { 1, 2, 3, 4, 5, 6, 7 }, "Theta(n^2)"),
            ("Lomuto (Last)  - Worst (toàn khóa trùng)", QuickSortVariants.PartitionScheme.Lomuto, PivotStrategy.Last, new[] { 4, 4, 4, 4, 4, 4, 4 }, "Theta(n^2)"),
            ("Hoare (First)  - Best (khóa phân biệt)", QuickSortVariants.PartitionScheme.Hoare, PivotStrategy.First, new[] { 4, 1, 3, 6, 2, 5, 7 }, "Theta(n log n)"),
            ("Hoare (First)  - Cân bằng (toàn khóa trùng)", QuickSortVariants.PartitionScheme.Hoare, PivotStrategy.First, new[] { 4, 4, 4, 4, 4, 4, 4 }, "Theta(n log n)"),
            ("Hoare (First)  - Worst (đã sắp xếp)", QuickSortVariants.PartitionScheme.Hoare, PivotStrategy.First, new[] { 1, 2, 3, 4, 5, 6, 7 }, "Theta(n^2)"),
            ("3-Way (First)  - Best (toàn khóa trùng)", QuickSortVariants.PartitionScheme.ThreeWay, PivotStrategy.First, new[] { 4, 4, 4, 4, 4, 4, 4 }, "Theta(n)"),
            ("3-Way (First)  - Best (khóa phân biệt)", QuickSortVariants.PartitionScheme.ThreeWay, PivotStrategy.First, new[] { 4, 2, 1, 3, 5, 6, 7 }, "Theta(n log n)"),
            ("3-Way (First)  - Worst (giảm dần, cực đại)", QuickSortVariants.PartitionScheme.ThreeWay, PivotStrategy.First, new[] { 7, 6, 5, 4, 3, 2, 1 }, "Theta(n^2)"),
        };

        foreach (var c in cases)
        {
            int[] arr = (int[])c.Input.Clone();
            var snap = QuickSortVariants.Sort(arr, c.Scheme, c.Pivot);
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i - 1] > arr[i])
                    throw new InvalidOperationException($"{c.Label}: Mảng chưa được sắp xếp đúng!");
            }
            string inputStr = $"[{string.Join(",", c.Input)}]";
            sb.AppendLine($"  {c.Label,-44} | {inputStr,-23} | {snap.CompareCount,4} | {snap.SwapCount,4} | {snap.MaxDepth,5} | {c.Complexity}");
        }
        sb.AppendLine();
    }

    private static string FormatRange(int[] a, int lo, int hi)
    {
        var items = new string[a.Length];
        for (int idx = 0; idx < a.Length; idx++)
        {
            items[idx] = (idx == lo && idx == hi) ? $"[{a[idx]}]" :
                         (idx == lo) ? $"|{a[idx]}" :
                         (idx == hi) ? $"{a[idx]}|" : a[idx].ToString();
        }
        return string.Join(", ", items);
    }

    private static string FormatWithHighlight(int[] a, int start, int end)
    {
        var items = new string[a.Length];
        for (int idx = 0; idx < a.Length; idx++)
        {
            items[idx] = (idx >= start && idx <= end) ? $"*{a[idx]}*" : a[idx].ToString();
        }
        return string.Join(", ", items);
    }

    private static void AssertMetricsMatch(SortMetrics actual, SortMetricsSnapshot expected, int[] sortedArr, string label)
    {
        for (int i = 1; i < sortedArr.Length; i++)
        {
            if (sortedArr[i - 1] > sortedArr[i])
                throw new InvalidOperationException($"{label}: Mảng chưa được sắp xếp đúng!");
        }
        if (actual.CompareCount != expected.CompareCount ||
            actual.SwapCount != expected.SwapCount ||
            actual.MaxDepth != expected.MaxDepth)
        {
            throw new InvalidOperationException(
                $"{label}: Sai lệch chỉ số giữa bản Trace ({actual.CompareCount}, {actual.SwapCount}, {actual.MaxDepth}) và QuickSortVariants ({expected.CompareCount}, {expected.SwapCount}, {expected.MaxDepth})!");
        }
    }
}
