using System;
using System.Runtime.CompilerServices;

namespace QuickSortUEH;

/// <summary>
/// Bộ đếm chuẩn hóa phục vụ đo lường công bằng giữa các biến thể Quick Sort:
/// CompareCount (so sánh khóa), SwapCount (hoán đổi thực sự i != j),
/// MaxDepth (độ sâu đệ quy cực đại) và ElapsedMs (thời gian chạy ms).
/// </summary>
public sealed class SortMetrics
{
    public long CompareCount { get; private set; }
    public long SwapCount { get; private set; }
    public int MaxDepth { get; private set; }
    public double ElapsedMs { get; set; }

    public void Reset()
    {
        CompareCount = 0;
        SwapCount = 0;
        MaxDepth = 0;
        ElapsedMs = 0;
    }

    /// <summary>
    /// So sánh hai khóa thông qua IComparable&lt;T&gt;.CompareTo và ghi nhận +1 phép so sánh.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Compare<T>(T a, T b) where T : IComparable<T>
    {
        CompareCount++;
        return a.CompareTo(b);
    }

    /// <summary>
    /// Hoán đổi hai phần tử A[i] và A[j]. Không tăng SwapCount nếu i == j.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Swap<T>(T[] array, int i, int j)
    {
        if (i == j)
        {
            return;
        }

        (array[i], array[j]) = (array[j], array[i]);
        SwapCount++;
    }

    /// <summary>
    /// Cập nhật độ sâu đệ quy lớn nhất đạt được trong quá trình sắp xếp.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RecordDepth(int depth)
    {
        if (depth > MaxDepth)
        {
            MaxDepth = depth;
        }
    }

    public SortMetricsSnapshot Snapshot() => new(CompareCount, SwapCount, MaxDepth, ElapsedMs);
}

public readonly record struct SortMetricsSnapshot(
    long CompareCount,
    long SwapCount,
    int MaxDepth,
    double ElapsedMs);
