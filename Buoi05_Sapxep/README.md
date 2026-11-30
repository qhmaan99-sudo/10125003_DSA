# Buổi 05 - Sắp xếp mảng(Heap Sort)

Họ tên: Phạm Nhật An

MSV: 10125003  
Lớp: 10125O.1

## Bài toán

Cho một mảng số nguyên `nums`. Hãy sắp xếp mảng theo thứ tự tăng dần và trả về mảng đó. Không dùng hàm sắp xếp có sẵn; độ phức tạp thời gian cần là `O(n log n)`.

## 1. Xác định input/output

- **Input:** Số nguyên `n` là số phần tử của mảng, sau đó là `n` số nguyên của mảng `nums`.
- **Output:** Các phần tử của `nums` sau khi được sắp xếp theo thứ tự tăng dần.

Ràng buộc: `1 <= nums.Length <= 5 * 10^4` và `-5 * 10^4 <= nums[i] <= 5 * 10^4`.

## 2. Thuật toán: Heap Sort

Em sử dụng Heap Sort và tự viết các hàm xử lý heap, không gọi `Array.Sort()` hay `List.Sort()`.

Đầu tiên, mảng được tổ chức thành **max heap**, nghĩa là phần tử cha luôn lớn hơn hoặc bằng hai phần tử con. Vì vậy, phần tử lớn nhất luôn nằm ở vị trí đầu mảng. Mỗi lần, đổi phần tử đầu với phần tử cuối của phần chưa sắp xếp. Phần tử lớn nhất sẽ được đặt đúng ở cuối mảng. Sau đó, chỉnh lại phần còn lại thành max heap và tiếp tục cho đến khi mảng đã được sắp xếp hoàn toàn.

- Độ phức tạp thời gian: `O(n log n)`.
- Bộ nhớ phụ: `O(1)` vì chỉ đổi chỗ trực tiếp trong mảng.

## 3. Mã giả

```text
Heapify(a, heapSize, root):
    largest = root
    left = 2 * root + 1
    right = 2 * root + 2

    nếu left < heapSize và a[left] > a[largest]:
        largest = left
    nếu right < heapSize và a[right] > a[largest]:
        largest = right

    nếu largest khác root:
        đổi chỗ a[root] và a[largest]
        Heapify(a, heapSize, largest)

HeapSort(a):
    n = số phần tử của a

    với i từ n / 2 - 1 giảm đến 0:
        Heapify(a, n, i)

    với end từ n - 1 giảm đến 1:
        đổi chỗ a[0] và a[end]
        Heapify(a, end, 0)
```

## 4. Demo

```text
Input:  [5, 2, 3, 1, 4]
Output: [1, 2, 3, 4, 5]
```

Khi chạy chương trình:

```text
Nhap so phan tu: 5
Nhap 5 so nguyen: 5 2 3 1 4
Mang sau khi sap xep: 1 2 3 4 5
```

## 5. Mã chương trình C#

```csharp
using System;

class Program
{
    static void Heapify(int[] a, int heapSize, int root)
    {
        while (true)
        {
            int largest = root;
            int left = 2 * root + 1;
            int right = 2 * root + 2;

            if (left < heapSize && a[left] > a[largest])
                largest = left;

            if (right < heapSize && a[right] > a[largest])
                largest = right;

            if (largest == root)
                return;

            int temp = a[root];
            a[root] = a[largest];
            a[largest] = temp;
            root = largest;
        }
    }

    static void HeapSort(int[] a)
    {
        int n = a.Length;

        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(a, n, i);

        for (int end = n - 1; end > 0; end--)
        {
            int temp = a[0];
            a[0] = a[end];
            a[end] = temp;
            Heapify(a, end, 0);
        }
    }

    static void Main()
    {
        Console.Write("Nhap so phan tu: ");

        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("So phan tu phai la so nguyen duong.");
            return;
        }

        Console.Write($"Nhap {n} so nguyen: ");
        string? line = Console.ReadLine();
        string[] input = (line ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (input.Length != n)
        {
            Console.WriteLine("So luong gia tri nhap vao khong dung.");
            return;
        }

        int[] nums = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[i], out nums[i]))
            {
                Console.WriteLine("Du lieu nhap vao phai la so nguyen.");
                return;
            }
        }

        HeapSort(nums);
        Console.WriteLine("Mang sau khi sap xep: " + string.Join(" ", nums));
    }
}
```
