using System;

namespace QuickSortUEH;

/// <summary>
/// Năm chiến lược chọn phần tử chốt (Pivot Selection) cho thuật toán Quick Sort.
/// </summary>
public enum PivotStrategy
{
    First,          // Phần tử đầu đoạn: lo
    Last,           // Phần tử cuối đoạn: hi
    Middle,         // Phần tử giữa đoạn: lo + (hi - lo) / 2
    Randomized,     // Ngẫu nhiên đồng đều trong [lo, hi] (CLRS §7.3)
    MedianOfThree   // Trung vị của 3 vị trí: đầu (lo), giữa (mid), cuối (hi) (CLRS Prob. 7-6)
}

public static class PivotSelector
{
    /// <summary>
    /// Chọn chỉ số của phần tử làm chốt trong đoạn [lo, hi].
    /// Các phép so sánh khóa (nếu có ở Median-of-Three) được ghi nhận đầy đủ vào metrics.
    /// </summary>
    public static int SelectPivotIndex<T>(
        T[] array,
        int lo,
        int hi,
        PivotStrategy strategy,
        SortMetrics metrics,
        Random? rng = null) where T : IComparable<T>
    {
        return strategy switch
        {
            PivotStrategy.First => lo,
            PivotStrategy.Last => hi,
            PivotStrategy.Middle => lo + ((hi - lo) / 2),
            PivotStrategy.Randomized => (rng ?? Random.Shared).Next(lo, hi + 1),
            PivotStrategy.MedianOfThree => SelectMedianOfThreeIndex(array, lo, hi, metrics),
            _ => throw new ArgumentOutOfRangeException(nameof(strategy), strategy, null)
        };
    }

    private static int SelectMedianOfThreeIndex<T>(
        T[] a,
        int lo,
        int hi,
        SortMetrics metrics) where T : IComparable<T>
    {
        int mid = lo + ((hi - lo) / 2);
        if (hi - lo < 2)
        {
            return mid;
        }

        // Xác định trung vị của 3 phần tử (a[lo], a[mid], a[hi]) với tối đa 3 phép so sánh khóa.
        bool loLeMid = metrics.Compare(a[lo], a[mid]) <= 0;
        bool midLeHi = metrics.Compare(a[mid], a[hi]) <= 0;

        if (loLeMid)
        {
            if (midLeHi)
            {
                return mid; // a[lo] <= a[mid] <= a[hi]
            }

            return metrics.Compare(a[lo], a[hi]) <= 0 ? hi : lo;
        }
        else
        {
            if (!midLeHi)
            {
                return mid; // a[lo] > a[mid] > a[hi]
            }

            return metrics.Compare(a[lo], a[hi]) <= 0 ? lo : hi;
        }
    }

    public static string ToVietnameseLabel(this PivotStrategy strategy) => strategy switch
    {
        PivotStrategy.First => "Chốt đầu (First)",
        PivotStrategy.Last => "Chốt cuối (Last)",
        PivotStrategy.Middle => "Chốt giữa (Middle)",
        PivotStrategy.Randomized => "Ngẫu nhiên (Randomized)",
        PivotStrategy.MedianOfThree => "Trung vị 3 (Median-of-3)",
        _ => strategy.ToString()
    };
}
