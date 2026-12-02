using System;
using System.Runtime.CompilerServices;

namespace QuickSortUEH;

/// <summary>
/// Cài đặt Generic 3 kỹ thuật phân hoạch chính của Quick Sort (CLRS Ch. 7):
/// 1. Lomuto Partition (§7.1)
/// 2. Hoare Partition (Problem 7-1)
/// 3. 3-Way Partition / Dutch National Flag (Problem 7-2)
/// </summary>
public static class QuickSortVariants
{
    public enum PartitionScheme
    {
        Lomuto,
        Hoare,
        ThreeWay
    }

    public static SortMetricsSnapshot Sort<T>(
        T[] array,
        PartitionScheme scheme,
        PivotStrategy strategy = PivotStrategy.Last,
        int randomSeed = 202607) where T : IComparable<T>
    {
        var metrics = new SortMetrics();
        if (array.Length <= 1)
        {
            metrics.RecordDepth(array.Length);
            return metrics.Snapshot();
        }

        Random? rng = strategy == PivotStrategy.Randomized ? new Random(randomSeed) : null;

        switch (scheme)
        {
            case PartitionScheme.Lomuto:
                QuickSortLomuto(array, 0, array.Length - 1, strategy, metrics, rng);
                break;
            case PartitionScheme.Hoare:
                QuickSortHoare(array, 0, array.Length - 1, strategy, metrics, rng);
                break;
            case PartitionScheme.ThreeWay:
                QuickSort3Way(array, 0, array.Length - 1, strategy, metrics, rng);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(scheme), scheme, null);
        }

        return metrics.Snapshot();
    }

    // Chọn chốt theo chiến lược và đưa về vị trí quy ước (targetIndex) của từng phân hoạch
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void MovePivotTo<T>(
        T[] a, int lo, int hi, int targetIndex,
        PivotStrategy strategy, SortMetrics metrics, Random? rng) where T : IComparable<T>
    {
        int pivotIndex = PivotSelector.SelectPivotIndex(a, lo, hi, strategy, metrics, rng);
        metrics.Swap(a, pivotIndex, targetIndex);
    }

    // =========================================================================
    // 1. LOMUTO PARTITION & QUICKSORT (CLRS §7.1)
    // Khoảng đệ quy kế tiếp: [lo, q - 1] và [q + 1, hi]
    // =========================================================================

    public static void QuickSortLomuto<T>(T[] a, int lo, int hi, PivotStrategy strategy,
        SortMetrics metrics, Random? rng = null, int depth = 1) where T : IComparable<T>
    {
        if (lo > hi) return;
        metrics.RecordDepth(depth); // Ghi nhận độ sâu cả lá 1 phần tử
        if (lo == hi) return;
        int q = LomutoPartition(a, lo, hi, strategy, metrics, rng);
        QuickSortLomuto(a, lo, q - 1, strategy, metrics, rng, depth + 1); // Nhánh trái < q
        QuickSortLomuto(a, q + 1, hi, strategy, metrics, rng, depth + 1); // Nhánh phải > q
    }

    public static int LomutoPartition<T>(T[] a, int lo, int hi, PivotStrategy strategy,
        SortMetrics metrics, Random? rng = null) where T : IComparable<T>
    {
        MovePivotTo(a, lo, hi, hi, strategy, metrics, rng);
        T pivot = a[hi]; // Chốt đặt ở cuối đoạn
        int i = lo - 1;  // Biên vùng <= pivot
        for (int j = lo; j < hi; j++)
        {
            if (metrics.Compare(a[j], pivot) <= 0)
            {
                i++;
                metrics.Swap(a, i, j); // Mở rộng vùng <= pivot
            }
        }
        metrics.Swap(a, i + 1, hi); // Đưa chốt về q = i + 1
        return i + 1;
    }

    // =========================================================================
    // 2. HOARE PARTITION & QUICKSORT (CLRS Problem 7-1)
    // Khoảng đệ quy kế tiếp: [lo, j] và [j + 1, hi] (giữ j ở nhánh trái)
    // =========================================================================

    public static void QuickSortHoare<T>(T[] a, int lo, int hi, PivotStrategy strategy,
        SortMetrics metrics, Random? rng = null, int depth = 1) where T : IComparable<T>
    {
        if (lo > hi) return;
        metrics.RecordDepth(depth);
        if (lo == hi) return;
        int j = HoarePartition(a, lo, hi, strategy, metrics, rng);
        QuickSortHoare(a, lo, j, strategy, metrics, rng, depth + 1);     // Giữ j ở nhánh trái!
        QuickSortHoare(a, j + 1, hi, strategy, metrics, rng, depth + 1); // Nhánh phải từ j + 1
    }

    public static int HoarePartition<T>(T[] a, int lo, int hi, PivotStrategy strategy,
        SortMetrics metrics, Random? rng = null) where T : IComparable<T>
    {
        MovePivotTo(a, lo, hi, lo, strategy, metrics, rng);
        T pivot = a[lo]; // Chốt đặt ở đầu đoạn
        int i = lo - 1;  // Xuất phát ngoài biên trái
        int j = hi + 1;  // Xuất phát ngoài biên phải
        while (true)
        {
            do
            {
                j--; // Lùi j tìm phần tử <= pivot
            } while (metrics.Compare(a[j], pivot) > 0);
            do
            {
                i++; // Tiến i tìm phần tử >= pivot
            } while (metrics.Compare(a[i], pivot) < 0);
            if (i >= j)
                return j; // Cắt nhau -> trả ranh giới j
            metrics.Swap(a, i, j);
        }
    }

    // =========================================================================
    // 3. 3-WAY PARTITION / DUTCH NATIONAL FLAG (CLRS Problem 7-2 / Dijkstra)
    // Chia 3 vùng: [lo .. lt-1] < pivot, [lt .. gt] == pivot, [gt+1 .. hi] > pivot
    // =========================================================================

    public static void QuickSort3Way<T>(T[] a, int lo, int hi, PivotStrategy strategy,
        SortMetrics metrics, Random? rng = null, int depth = 1) where T : IComparable<T>
    {
        if (lo > hi) return;
        metrics.RecordDepth(depth);
        if (lo == hi) return;
        (int lt, int gt) = Partition3Way(a, lo, hi, strategy, metrics, rng);
        QuickSort3Way(a, lo, lt - 1, strategy, metrics, rng, depth + 1); // Vùng < pivot
        QuickSort3Way(a, gt + 1, hi, strategy, metrics, rng, depth + 1); // Vùng > pivot
    }

    public static (int lt, int gt) Partition3Way<T>(T[] a, int lo, int hi,
        PivotStrategy strategy, SortMetrics metrics, Random? rng = null) where T : IComparable<T>
    {
        MovePivotTo(a, lo, hi, lo, strategy, metrics, rng);
        T pivot = a[lo]; // Chốt đặt ở đầu đoạn
        int lt = lo;     // Biên vùng < pivot
        int i = lo + 1;  // Con trỏ đang xét
        int gt = hi;     // Biên vùng > pivot
        while (i <= gt)
        {
            int cmp = metrics.Compare(a[i], pivot);
            if (cmp < 0)
            {
                metrics.Swap(a, lt, i); // Đẩy phần tử nhỏ về bên trái
                lt++;
                i++;
            }
            else if (cmp > 0)
            {
                metrics.Swap(a, i, gt);
                gt--; // Giữ nguyên i!
            }
            else
            {
                i++; // Mở rộng vùng == pivot
            }
        }
        return (lt, gt);
    }

    public static string ToVietnameseLabel(this PartitionScheme scheme) => scheme switch
    {
        PartitionScheme.Lomuto => "Lomuto Partition (CLRS)",
        PartitionScheme.Hoare => "Hoare Partition (CLRS)",
        PartitionScheme.ThreeWay => "3-Way Partition (DNF)",
        _ => scheme.ToString()
    };
}
