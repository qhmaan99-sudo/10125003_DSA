# Buổi 02 - Bài tập áp dụng

Họ tên: Phạm Nhật An<br>
MSV: 10125003<br>
Lớp: 10125O.1

Project này gồm toàn bộ sáu bài trong đề. Mỗi bài được chọn từ menu của chương trình.

| Bài | Nội dung | Hai cách cài đặt | Độ phức tạp chính |
|---|---|---|---|
| 1 | Tháp Hà Nội | Đệ quy, lặp với 3 stack | Θ(2ⁿ) |
| 2 | Tìm kiếm nhị phân | Lặp, đệ quy | Θ(log n) |
| 3 | Kiểm tra số nguyên tố | Duyệt đến `n - 1`, duyệt đến `√n` | O(n), O(√n) |
| 4 | Liệt kê số hoàn hảo nhỏ hơn N | Duyệt mọi ước, duyệt đến `√n` | O(N²), O(N√N) |
| 5 | Fibonacci thứ n | Đệ quy trực tiếp, lặp | O(2ⁿ), O(n) |
| 6 | Sắp xếp dãy số thực | Bubble Sort, Selection Sort | O(n²) |

## Bài 1 - Tháp Hà Nội

Hệ thức thời gian: `T(n) = 2T(n - 1) + 1`, với `T(1) = 1`. Suy ra `T(n) = 2ⁿ - 1 = Θ(2ⁿ)`.

Chương trình in các bước chuyển đĩa bằng cả đệ quy và cách lặp dùng ba `Stack`.

## Bài 2 - Tìm kiếm nhị phân

Mảng đầu vào phải tăng dần. Tại mỗi bước chỉ giữ lại một nửa mảng, vì vậy:

```text
T(n) = T(n / 2) + Θ(1), T(1) = Θ(1)  ⇒  T(n) = Θ(log n)
```

Có hai cài đặt: vòng lặp dùng hai chỉ số `left`, `right`, và đệ quy. Chương trình còn đo 10.000 lượt tìm kiếm của mỗi cách bằng `Stopwatch`.

## Bài 3 - Kiểm tra số nguyên tố

- Cơ bản: thử các ước từ 2 đến `n - 1` — `O(n)`.
- Cải tiến: chỉ thử đến khi `divisor > n / divisor` — `O(√n)`.

## Bài 4 - Liệt kê số hoàn hảo

Số hoàn hảo là số dương bằng tổng các ước dương thực sự của nó, ví dụ `28 = 1 + 2 + 4 + 7 + 14`.

- Cơ bản: kiểm tra mọi ước từ 1 đến `n - 1`.
- Cải tiến: xét các cặp ước đến `√n`.

## Bài 5 - Fibonacci thứ n

`F(0) = 0`, `F(1) = 1`, `F(n) = F(n - 1) + F(n - 2)`.

Chương trình cài đặt đệ quy trực tiếp và vòng lặp. Đệ quy có thời gian `O(2ⁿ)`, còn vòng lặp dùng `O(n)` thời gian và `O(1)` bộ nhớ phụ.

## Bài 6 - Sắp xếp dãy số thực

Chương trình sắp xếp tăng dần bằng Bubble Sort và Selection Sort, không dùng hàm sắp xếp có sẵn. Cả hai có độ phức tạp xấu nhất `O(n²)`; Bubble Sort có thể dừng sớm nếu dãy đã tăng dần.

## Cách chạy

```bash
dotnet run --project Buoi02_BaiTapApDung
```

Ví dụ chọn Bài 2:

```text
Chọn bài (1-6): 2
Nhập số phần tử n: 7
Nhập 7 số nguyên tăng dần: 2 5 8 12 16 23 38
Nhập giá trị cần tìm: 16
Lặp: chỉ số 4
Đệ quy: chỉ số 4
```
