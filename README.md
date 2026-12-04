# Đồ án Cấu trúc Dữ liệu và Giải thuật (UEH) - Đề 5: Quick Sort

Kho lưu trữ mã nguồn cài đặt, kiểm thử tự động, xuất vết từng bước (Step Tracer) và đo thực nghiệm hiệu năng thuật toán **Quick Sort** trên **C# (.NET 10)** của **Nhóm 07**.

- **Trường:** Đại học Kinh tế TP. Hồ Chí Minh (UEH) — Khoa Công nghệ thông tin kinh doanh
- **Học phần:** Cấu trúc Dữ liệu và Giải thuật
- **Mã lớp học phần:** `26C1INF50900702`
- **Giảng viên hướng dẫn:** ThS. Phan Hiền

---

## 1. Thành viên Nhóm 07

| STT | Họ và tên | MSSV | Vai trò |
| :-: | :--- | :-: | :--- |
| 1 | **Võ Thanh Viễn** | `31251025064` | Nhóm trưởng |
| 2 | **Cao Bách Tùng** | `31251027646` | Thành viên |
| 3 | **Lê Gia Phúc** | `31251021886` | Thành viên |
| 4 | **Phạm Hồ Duy Khánh** | `31251022789` | Thành viên |
| 5 | **Ngô Sỹ Nhân** | `31251023309` | Thành viên |
| 6 | **Nguyễn Lữ Khôi Nguyên** | `31251024559` | Thành viên |

---

## 2. Cấu trúc mã nguồn

Toàn bộ mã nguồn được viết theo kiểu tổng quát (`Generic T : IComparable<T>`) trên nền tảng `.NET 10`:

```text
QuickSort_Group07_UEH/
├── QuickSortUEH.slnx         # Solution file (.NET)
├── QuickSortUEH.csproj       # Cấu hình dự án C# (.NET 10, Nullable & ImplicitUsings)
├── Program.cs                # Điểm vào CLI (--all, --test, --trace, --bench, --help)
├── QuickSortVariants.cs      # Cài đặt 3 kỹ thuật phân hoạch: Lomuto, Hoare (CLRS), 3-Way (DNF)
├── PivotStrategy.cs          # 5 chiến lược chọn chốt: First, Last, Middle, Randomized, MedianOfThree
├── SortMetrics.cs            # Bộ đếm chuẩn hóa: CompareCount, SwapCount (bỏ qua i == j), MaxDepth, ElapsedMs
├── StepTracer.cs             # Phần A: Xuất kết quả từng bước & đối chiếu Best/Worst Case (n = 7)
└── BenchmarkRunner.cs        # Phần B: Kiểm thử 195 kịch bản & 2 thí nghiệm thực đo (Thread Stack 128 MB)
