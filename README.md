# Đồ án cuối kỳ: Cấu trúc dữ liệu và giải thuật - Đề tài: Quick Sort

Kho lưu trữ mã nguồn cài đặt, kiểm thử và dữ liệu thực nghiệm cho đồ án môn học **Cấu trúc dữ liệu và giải thuật** của **Nhóm 07** tại Đại học Kinh tế TP. Hồ Chí Minh (UEH).

## 1. Thông tin chung

- **Môn học:** Cấu trúc dữ liệu và giải thuật
- **Đề tài:** Thuật toán Quick Sort (phân hoạch Lomuto, Hoare và 3-Way)
- **Mã lớp học phần:** `26C1INF50900702`
- **Giảng viên phụ trách:** ThS. Phan Hiền
- **Nhóm thực hiện:** Nhóm 07

| STT | Họ và tên | MSSV | Vai trò |
| :-: | :--- | :-: | :--- |
| 1 | Võ Thanh Viễn | `31251025064` | Nhóm trưởng |
| 2 | Cao Bách Tùng | `31251027646` | Thành viên |
| 3 | Lê Gia Phúc | `31251021886` | Thành viên |
| 4 | Ngô Sỹ Nhân | `31251023309` | Thành viên |
| 5 | Phạm Hồ Duy Khánh | `31251022789` | Thành viên |
| 6 | Nguyễn Lữ Khôi Nguyên | `31251021294` | Thành viên |

---

## 2. Cấu trúc kho lưu trữ

Chương trình được xây dựng trên ngôn ngữ **C# (.NET 10)** với kiểu tổng quát `IComparable<T>`:

```text
QuickSort_Group07_UEH/
├── QuickSortUEH.slnx          # Tệp solution của dự án
├── QuickSortUEH.csproj        # Tệp cấu hình dự án C# (.NET 10)
├── Program.cs                 # Điểm vào chương trình và xử lý tham số dòng lệnh
├── QuickSortVariants.cs       # Cài đặt 3 kỹ thuật phân hoạch: Lomuto, Hoare (CLRS) và 3-Way
├── PivotStrategy.cs           # Cài đặt 5 chiến lược chọn chốt: First, Last, Middle, Randomized, MedianOfThree
├── SortMetrics.cs             # Bộ đếm số phép so sánh, số lần hoán đổi (i != j), độ sâu đệ quy và thời gian
├── StepTracer.cs              # Xuất chi tiết từng bước phân hoạch và đối chiếu trên mảng mẫu n = 7
├── BenchmarkRunner.cs         # Kiểm thử tự động 195 kịch bản và chạy 2 thí nghiệm đo hiệu năng
└── results/
    ├── trace_output.txt       # Kết quả xuất từng bước của các kỹ thuật phân hoạch (Phần A)
    ├── benchmark_summary.txt  # Bản tóm tắt kết quả kiểm thử và đo thực nghiệm (Phần B)
    ├── exp1_partition.csv     # Dữ liệu đo Thí nghiệm 1 (so sánh 3 kỹ thuật phân hoạch)
    └── exp2_pivot.csv         # Dữ liệu đo Thí nghiệm 2 (so sánh 5 chiến lược chọn chốt)
```

---

## 3. Hướng dẫn biên dịch và thực thi

### Yêu cầu môi trường
- .NET 10 SDK trở lên.

### Biên dịch và chạy chương trình
```bash
# Tải mã nguồn
git clone [https://github.com/ThanhVien1407/QuickSort_Group07_UEH.git](https://github.com/ThanhVien1407/QuickSort_Group07_UEH.git)
cd QuickSort_Group07_UEH

# Biên dịch ở chế độ Release
dotnet build -c Release QuickSortUEH.csproj

# Chạy toàn bộ kiểm thử, xuất vết từng bước và thực nghiệm
dotnet run --no-build -c Release -- --all
```

### Các tùy chọn dòng lệnh hỗ trợ
- `--all`: Chạy đầy đủ kiểm thử, xuất kết quả từng bước và 2 thí nghiệm thực nghiệm.
- `--test`: Chạy bộ kiểm thử tự động gồm 195 kịch bản (3 phân hoạch × 5 chiến lược chọn chốt × 13 bộ dữ liệu).
- `--trace`: Xuất kết quả từng bước và đối chiếu trường hợp tốt nhất, xấu nhất trên mảng mẫu `n = 7`.
- `--bench`: Chạy kiểm thử và 2 thí nghiệm đo hiệu năng trên kích thước `n = 10.000`.
- `--help`: Hiển thị hướng dẫn các tham số.

---

## 4. Tóm tắt kết quả kiểm thử và thực nghiệm

- **Kiểm thử tính đúng đắn:** Đạt `195/195` kịch bản kiểm thử tự động trên nhiều dạng dữ liệu đầu vào (mảng rỗng, 1 phần tử, 2 phần tử, toàn phần tử bằng nhau, tăng dần, giảm dần, ngẫu nhiên và 80% trùng lặp).

### Thí nghiệm 1: So sánh 3 kỹ thuật phân hoạch (`n = 10.000`, chọn chốt giữa `Middle`)

| Tập dữ liệu | Kỹ thuật phân hoạch | Số phép so sánh | Số hoán đổi | Độ sâu đệ quy | Trung vị (ms) |
| :--- | :--- | :---: | :---: | :---: | :---: |
| Mảng ngẫu nhiên | Lomuto (CLRS) | 151.668 | 77.044 | 30 | 3,979 |
| Mảng ngẫu nhiên | Hoare (CLRS) | 201.716 | 38.844 | 35 | 4,680 |
| Mảng ngẫu nhiên | 3-Way (DNF) | 157.765 | 159.381 | 30 | 5,811 |
| Mảng 80% trùng lặp | Lomuto (CLRS) | 32.166.611 | 27.743 | 8.010 | 48,843 |
| Mảng 80% trùng lặp | Hoare (CLRS) | 162.601 | 63.589 | 28 | 1,649 |
| Mảng 80% trùng lặp | 3-Way (DNF) | 31.707 | 24.050 | 25 | 0,552 |

### Thí nghiệm 2: So sánh 5 chiến lược chọn chốt (`n = 10.000`, mảng tăng dần, phân hoạch Lomuto)

| Chiến lược chọn chốt | Số phép so sánh | Số hoán đổi | Độ sâu đệ quy | Trung vị (ms) |
| :--- | :---: | :---: | :---: | :---: |
| Chốt cuối (`Last`) | 49.995.000 | 0 | 10.000 | 64,832 |
| Chốt đầu (`First`) | 49.995.000 | 19.998 | 10.000 | 63,651 |
| Chốt giữa (`Middle`) | 113.631 | 11.808 | 14 | 0,471 |
| Ngẫu nhiên (`Randomized`) | 156.209 | 9.972 | 32 | 0,748 |
| Trung vị 3 phần tử (`MedianOfThree`) | 121.821 | 11.808 | 14 | 0,630 |

---

## 5. Tài liệu tham khảo

1. C. A. R. Hoare, "Quicksort," *The Computer Journal*, vol. 5, no. 1, pp. 10–16, 1962.
2. T. H. Cormen, C. E. Leiserson, R. L. Rivest, and C. Stein, *Introduction to Algorithms*, 4th ed., MIT Press, 2022.
3. E. W. Dijkstra, *A Discipline of Programming*, Prentice-Hall, 1976.
4. D. R. Musser, "Introspective Sorting and Selection Algorithms," *Software: Practice and Experience*, vol. 27, no. 8, pp. 983–993, 1997.
5. M. McMillan, *Data Structures and Algorithms Using C#*, Cambridge University Press, 2007.
