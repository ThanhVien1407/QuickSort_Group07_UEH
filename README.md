# Đồ án Cấu trúc Dữ liệu và Giải thuật (UEH) — Đề 5: Quick Sort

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
```

---

## 3. Hướng dẫn biên dịch và chạy chương trình

### Yêu cầu môi trường
- [.NET 10 SDK](https://dotnet.microsoft.com/download) trở lên.

### Tải mã nguồn và chạy
```bash
# 1. Clone repository
git clone [https://github.com/ThanhVien1407/QuickSort_Group07_UEH.git](https://github.com/ThanhVien1407/QuickSort_Group07_UEH.git)
cd QuickSort_Group07_UEH

# 2. Biên dịch ở chế độ Release (tối ưu JIT)
dotnet build -c Release QuickSortUEH.csproj

# 3. Chạy toàn bộ: Kiểm thử 195 kịch bản + Xuất vết từng bước + Benchmark
dotnet run --no-build -c Release -- --all
```

### Các tùy chọn dòng lệnh (CLI)
- `--all` : Chạy toàn bộ kiểm thử, xuất vết từng bước và 2 thí nghiệm thực đo.
- `--test` : Chỉ chạy bộ kiểm thử tự động `195` kịch bản (3 phân hoạch × 5 chiến lược chọn chốt × 13 bộ dữ liệu).
- `--trace` : Chỉ xuất chi tiết từng bước phân hoạch và đối chiếu Best/Worst Case trên mảng mẫu `n = 7`.
- `--bench` : Chạy kiểm thử và 2 thí nghiệm đo hiệu năng trên `n = 10.000`.
- `--help` (`-h`, `/?`) : Hiển thị hướng dẫn sử dụng.

---

## 4. Tóm tắt kết quả kiểm chứng & thực nghiệm

### Kiểm thử tự động
- Thông qua **`195 / 195`** kịch bản kiểm thử toàn tổ hợp (`[VERIFY OK]`), bao gồm mảng rỗng, 1 phần tử, 2 phần tử, toàn khóa trùng lặp, tăng dần, giảm dần, ngẫu nhiên và 80% trùng lặp.

### Thí nghiệm 1 — Tác động của 3 kỹ thuật phân hoạch (`n = 10.000`, `PivotStrategy.Middle`)

| Tập dữ liệu | Kỹ thuật phân hoạch | Số so sánh (Cmp) | Hoán đổi (Swap) | MaxDepth | Median (ms) |
| :--- | :--- | :---: | :---: | :---: | :---: |
| **Ngẫu nhiên** | Lomuto (CLRS §7.1) | 151.668 | 77.044 | 30 | 3,979 ms |
| **Ngẫu nhiên** | Hoare (CLRS Prob. 7-1) | 201.716 | **38.844** | 35 | 4,680 ms |
| **Ngẫu nhiên** | 3-Way (DNF / Prob. 7-2) | 157.765 | 159.381 | 30 | 5,811 ms |
| **80% trùng lặp** | Lomuto (CLRS §7.1) | 32.166.611 | 27.743 | 8.010 | 48,843 ms |
| **80% trùng lặp** | Hoare (CLRS Prob. 7-1) | 162.601 | 63.589 | 28 | 1,649 ms |
| **80% trùng lặp** | 3-Way (DNF / Prob. 7-2) | **31.707** | **24.050** | **25** | **0,552 ms** |

- Trên mảng ngẫu nhiên: **Hoare** giảm số phép hoán đổi thực sự xuống gần một nửa (**~1,98 lần**) so với Lomuto.
- Trên mảng 80% khóa trùng: **3-Way (DNF)** hoàn tất trong `0,552 ms` — nhanh gấp **~89 lần** Lomuto và **~3,0 lần** Hoare.

### Thí nghiệm 2 — Tác động của 5 chiến lược chọn chốt (`n = 10.000`, mảng tăng dần, Lomuto)

| Chiến lược chọn chốt | Số so sánh (Cmp) | Hoán đổi (Swap) | MaxDepth | Median (ms) |
| :--- | :---: | :---: | :---: | :---: |
| Chốt cuối (`Last`) | 49.995.000 | 0 | 10.000 | 64,832 ms |
| Chốt đầu (`First`) | 49.995.000 | 19.998 | 10.000 | 63,651 ms |
| Chốt giữa (`Middle`) | 113.631 | 11.808 | **14** | **0,471 ms** |
| Ngẫu nhiên (`Randomized`) | 156.209 | 9.972 | 32 | 0,748 ms |
| Trung vị 3 (`MedianOfThree`) | 121.821 | 11.808 | **14** | **0,630 ms** |

- `Middle` và `MedianOfThree` rút độ sâu ngăn xếp từ `10.000` tầng xuống còn đúng **`14` tầng**, tăng tốc **~101–138 lần** so với chọn chốt cố định ở hai đầu.

---

## 5. Tài liệu tham khảo chính
1. Thomas H. Cormen et al. (2022), *Introduction to Algorithms (4th Edition)*, Chapter 7: Quicksort, MIT Press.
2. Michael McMillan (2007), *Data Structures and Algorithms Using C#*, Chapter 1: Timing Tests & Generic Swap, Cambridge University Press.
3. ThS. Phan Hiền (2025/2026), *Bài giảng & Hướng dẫn Đồ án môn Cấu trúc Dữ liệu và Giải thuật*, UEH.
