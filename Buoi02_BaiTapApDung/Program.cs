using System.Diagnostics;

class Program
{
    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value)) return value;
            Console.WriteLine("Vui lòng nhập một số nguyên.");
        }
    }

    static int[] ReadSortedArray()
    {
        int n;
        do n = ReadInt("Nhập số phần tử n: "); while (n <= 0);
        while (true)
        {
            Console.Write($"Nhập {n} số nguyên tăng dần: ");
            string[] values = (Console.ReadLine() ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (values.Length == n && values.All(value => int.TryParse(value, out _)))
            {
                int[] numbers = values.Select(int.Parse).ToArray();
                if (numbers.Zip(numbers.Skip(1), (a, b) => a <= b).All(ok => ok)) return numbers;
            }
            Console.WriteLine("Dữ liệu chưa hợp lệ hoặc chưa tăng dần. Nhập lại.");
        }
    }

    // Bài 1 - Tháp Hà Nội: cách đệ quy.
    static void HanoiRecursive(int n, char source, char auxiliary, char destination)
    {
        if (n == 0) return;
        HanoiRecursive(n - 1, source, destination, auxiliary);
        Console.WriteLine($"Chuyển đĩa {n} từ {source} sang {destination}");
        HanoiRecursive(n - 1, auxiliary, source, destination);
    }

    // Bài 1 - Tháp Hà Nội: cách lặp dùng ba stack.
    static void HanoiIterative(int n)
    {
        Stack<int> source = new(Enumerable.Range(1, n).Reverse());
        Stack<int> auxiliary = new();
        Stack<int> destination = new();
        (Stack<int> Stack, char Name) first = (source, 'A');
        (Stack<int> Stack, char Name) second = n % 2 == 0 ? (destination, 'C') : (auxiliary, 'B');
        (Stack<int> Stack, char Name) third = n % 2 == 0 ? (auxiliary, 'B') : (destination, 'C');

        void MoveLegal((Stack<int> Stack, char Name) from, (Stack<int> Stack, char Name) to)
        {
            if (from.Stack.Count == 0 || (to.Stack.Count > 0 && from.Stack.Peek() > to.Stack.Peek()))
                (from, to) = (to, from);
            int disk = from.Stack.Pop();
            to.Stack.Push(disk);
            Console.WriteLine($"Chuyển đĩa {disk} từ {from.Name} sang {to.Name}");
        }

        long moves = (1L << n) - 1;
        for (long move = 1; move <= moves; move++)
        {
            if (move % 3 == 1) MoveLegal(first, second);
            else if (move % 3 == 2) MoveLegal(first, third);
            else MoveLegal(second, third);
        }
    }

    // Bài 2 - Tìm kiếm nhị phân: lặp và đệ quy.
    static int BinarySearchIterative(int[] numbers, int target)
    {
        int left = 0, right = numbers.Length - 1;
        while (left <= right)
        {
            int middle = left + (right - left) / 2;
            if (numbers[middle] == target) return middle;
            if (numbers[middle] < target) left = middle + 1;
            else right = middle - 1;
        }
        return -1;
    }

    static int BinarySearchRecursive(int[] numbers, int target, int left, int right)
    {
        if (left > right) return -1;
        int middle = left + (right - left) / 2;
        if (numbers[middle] == target) return middle;
        return numbers[middle] < target
            ? BinarySearchRecursive(numbers, target, middle + 1, right)
            : BinarySearchRecursive(numbers, target, left, middle - 1);
    }

    static long MeasureTicks(Func<int> action)
    {
        _ = action();
        Stopwatch timer = Stopwatch.StartNew();
        int result = 0;
        for (int i = 0; i < 10_000; i++) result ^= action();
        timer.Stop();
        GC.KeepAlive(result);
        return timer.ElapsedTicks;
    }

    // Bài 3 - kiểm tra số nguyên tố: cơ bản và tối ưu căn bậc hai.
    static bool IsPrimeBasic(int n)
    {
        if (n < 2) return false;
        for (int divisor = 2; divisor < n; divisor++) if (n % divisor == 0) return false;
        return true;
    }

    static bool IsPrimeOptimized(int n)
    {
        if (n < 2) return false;
        for (int divisor = 2; divisor <= n / divisor; divisor++) if (n % divisor == 0) return false;
        return true;
    }

    // Bài 4 - số hoàn hảo: duyệt toàn bộ ước và chỉ duyệt đến căn bậc hai.
    static bool IsPerfectBasic(int n)
    {
        if (n <= 1) return false;
        int sum = 1;
        for (int divisor = 2; divisor < n; divisor++) if (n % divisor == 0) sum += divisor;
        return sum == n;
    }

    static bool IsPerfectOptimized(int n)
    {
        if (n <= 1) return false;
        int sum = 1;
        for (int divisor = 2; divisor <= n / divisor; divisor++)
        {
            if (n % divisor != 0) continue;
            sum += divisor;
            int pair = n / divisor;
            if (pair != divisor) sum += pair;
        }
        return sum == n;
    }

    // Bài 5 - Fibonacci: đệ quy trực tiếp và lặp.
    static long FibonacciRecursive(int n) => n < 2 ? n : FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);

    static long FibonacciIterative(int n)
    {
        long previous = 0, current = 1;
        for (int i = 2; i <= n; i++) (previous, current) = (current, previous + current);
        return n == 0 ? 0 : current;
    }

    // Bài 6 - sắp xếp dãy số thực: Bubble Sort và Selection Sort.
    static void BubbleSort(double[] values)
    {
        for (int end = values.Length - 1; end > 0; end--)
        {
            bool swapped = false;
            for (int i = 0; i < end; i++)
            {
                if (values[i] <= values[i + 1]) continue;
                (values[i], values[i + 1]) = (values[i + 1], values[i]);
                swapped = true;
            }
            if (!swapped) return;
        }
    }

    static void SelectionSort(double[] values)
    {
        for (int start = 0; start < values.Length - 1; start++)
        {
            int minimum = start;
            for (int i = start + 1; i < values.Length; i++) if (values[i] < values[minimum]) minimum = i;
            (values[start], values[minimum]) = (values[minimum], values[start]);
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("BÀI TẬP ÁP DỤNG - BUỔI 2");
        Console.WriteLine("1. Tháp Hà Nội\n2. Tìm kiếm nhị phân\n3. Kiểm tra số nguyên tố");
        Console.WriteLine("4. Liệt kê số hoàn hảo\n5. Fibonacci thứ n\n6. Sắp xếp dãy số");
        int choice = ReadInt("Chọn bài (1-6): ");

        switch (choice)
        {
            case 1:
                int disks = ReadInt("Nhập số đĩa (1-15): ");
                if (disks is < 1 or > 15) { Console.WriteLine("Số đĩa phải từ 1 đến 15."); break; }
                Console.WriteLine("\nCách đệ quy:"); HanoiRecursive(disks, 'A', 'B', 'C');
                Console.WriteLine("\nCách lặp:"); HanoiIterative(disks);
                break;
            case 2:
                int[] numbers = ReadSortedArray();
                int target = ReadInt("Nhập giá trị cần tìm: ");
                int iterative = BinarySearchIterative(numbers, target);
                int recursive = BinarySearchRecursive(numbers, target, 0, numbers.Length - 1);
                Console.WriteLine($"Lặp: {(iterative >= 0 ? $"chỉ số {iterative}" : "không tìm thấy")}");
                Console.WriteLine($"Đệ quy: {(recursive >= 0 ? $"chỉ số {recursive}" : "không tìm thấy")}");
                Console.WriteLine($"10.000 lần chạy: lặp {MeasureTicks(() => BinarySearchIterative(numbers, target))} ticks, đệ quy {MeasureTicks(() => BinarySearchRecursive(numbers, target, 0, numbers.Length - 1))} ticks.");
                break;
            case 3:
                int primeNumber = ReadInt("Nhập n: ");
                Console.WriteLine($"Cơ bản: {IsPrimeBasic(primeNumber)} | Cải tiến: {IsPrimeOptimized(primeNumber)}");
                break;
            case 4:
                int limit = ReadInt("Liệt kê các số hoàn hảo nhỏ hơn N, N = ");
                Console.WriteLine("Cơ bản: " + string.Join(" ", Enumerable.Range(1, Math.Max(0, limit - 1)).Where(IsPerfectBasic)));
                Console.WriteLine("Cải tiến: " + string.Join(" ", Enumerable.Range(1, Math.Max(0, limit - 1)).Where(IsPerfectOptimized)));
                break;
            case 5:
                int fibonacciIndex = ReadInt("Nhập n (0-45): ");
                if (fibonacciIndex is < 0 or > 45) { Console.WriteLine("n phải từ 0 đến 45."); break; }
                Console.WriteLine($"Đệ quy: F({fibonacciIndex}) = {FibonacciRecursive(fibonacciIndex)}");
                Console.WriteLine($"Lặp: F({fibonacciIndex}) = {FibonacciIterative(fibonacciIndex)}");
                break;
            case 6:
                Console.Write("Nhập các số thực, cách nhau bởi dấu cách: ");
                double[] values = (Console.ReadLine() ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
                double[] bubble = values.ToArray(), selection = values.ToArray();
                BubbleSort(bubble); SelectionSort(selection);
                Console.WriteLine("Bubble Sort: " + string.Join(" ", bubble));
                Console.WriteLine("Selection Sort: " + string.Join(" ", selection));
                break;
            default:
                Console.WriteLine("Lựa chọn không hợp lệ.");
                break;
        }
    }
}
