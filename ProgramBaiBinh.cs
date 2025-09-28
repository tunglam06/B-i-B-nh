using System;
using System.Linq;

class Program
{
    static Random rnd = new Random();

    // 1. Hoán đổi giá trị hai số
    static void Swap(ref int a, ref int b)
    {
        int tmp = a;
        a = b;
        b = tmp;
    }

    // 2. Kiểm tra d có phải là ước của n hay không (cả d và n là số nguyên dương)
    static bool IsDivisor(int d, int n)
    {
        if (d <= 0) return false;
        return n % d == 0;
    }

    // 3. Tính tổng của các tham số (số tham số không xác định trước)
    static int SumParams(params int[] nums)
    {
        int s = 0;
        foreach (var x in nums) s += x;
        return s;
    }

    // 4. Phát sinh mảng N số nguyên ngẫu nhiên (N nhập từ bàn phím)
    static int[] GenerateRandomArray(int n, int minValue = 0, int maxValue = 100)
    {
        if (n <= 0) return new int[0];
        int[] a = new int[n];
        for (int i = 0; i < n; i++) a[i] = rnd.Next(minValue, maxValue + 1);
        return a;
    }

    // 5. In mảng các số nguyên, phần tử phân cách bởi dấu phẩy
    static void PrintArray(int[] a)
    {
        if (a == null || a.Length == 0)
        {
            Console.WriteLine("(Mảng rỗng)");
            return;
        }
        Console.WriteLine(string.Join(", ", a));
    }

    // 6. Nhập số X, tìm xem X có tồn tại trong mảng hay không.
    //    Nếu có trả về vị trí xuất hiện sau cùng của X, không có thì trả về -1.
    //    (Trả về index 0-based; khi in mình cũng hiển thị vị trí theo 1-based để dễ hiểu)
    static int LastIndexOf(int[] a, int x)
    {
        if (a == null) return -1;
        for (int i = a.Length - 1; i >= 0; i--)
            if (a[i] == x) return i;
        return -1;
    }

    // 7. Kiểm tra số hoàn thiện (perfect number)
    static bool IsPerfect(int n)
    {
        if (n <= 1) return false;
        int sum = 1; // 1 luôn là ước của mọi số >1
        int limit = (int)Math.Sqrt(n);
        for (int d = 2; d <= limit; d++)
        {
            if (n % d == 0)
            {
                sum += d;
                int pair = n / d;
                if (pair != d) sum += pair;
            }
        }
        return sum == n;
    }

    static void PrintPerfectNumbers(int[] a)
    {
        if (a == null || a.Length == 0)
        {
            Console.WriteLine("(Mảng rỗng)");
            return;
        }
        var perfects = a.Where(x => IsPerfect(x)).ToArray();
        if (perfects.Length == 0) Console.WriteLine("Không có số hoàn thiện trong mảng.");
        else Console.WriteLine("Các số hoàn thiện trong mảng: " + string.Join(", ", perfects));
    }

    // 8. Kiểm tra mảng đã sắp giảm dần chưa
    static bool IsSortedDescending(int[] a)
    {
        if (a == null || a.Length <= 1) return true;
        for (int i = 0; i < a.Length - 1; i++)
            if (a[i] < a[i + 1]) return false;
        return true;
    }

    // 9. Sắp xếp tăng dần (không dùng hàm có sẵn) — dùng selection sort
    static void SortAscending(int[] a)
    {
        if (a == null) return;
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
                if (a[j] < a[minIdx]) minIdx = j;
            // đổi a[i] và a[minIdx]
            if (minIdx != i)
            {
                int tmp = a[i];
                a[i] = a[minIdx];
                a[minIdx] = tmp;
            }
        }
    }

    // Helper đọc số nguyên an toàn
    static int ReadInt(string prompt = "")
    {
        while (true)
        {
            if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
            string s = Console.ReadLine();
            if (int.TryParse(s, out int v)) return v;
            Console.WriteLine("Giá trị không hợp lệ. Hãy nhập số nguyên.");
        }
    }

    // Menu chính (10. Viết menu cho phép lựa chọn các hàm và thực thi)
    static void Main()
    {
        int[] arr = null;
        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Hoán đôi hai số");
            Console.WriteLine("2. Kiểm tra 1 số có phải ước của số khác không");
            Console.WriteLine("3. Tính tổng (số tham số tùy ý)");
            Console.WriteLine("4. Phát sinh mảng ngẫu nhiên (nhập N từ bàn phím)");
            Console.WriteLine("5. In mảng");
            Console.WriteLine("6. Tìm vị trí xuất hiện sau cùng của X trong mảng");
            Console.WriteLine("7. In các phần tử là số hoàn thiện trong mảng");
            Console.WriteLine("8. Kiểm tra mảng có sắp giảm dần không");
            Console.WriteLine("9. Sắp xếp mảng theo thứ tự tăng dần (không dùng hàm có sẵn)");
            Console.WriteLine("10. Thoát");
            Console.Write("Chọn (1-10): ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                int a = ReadInt("Nhập a: ");
                int b = ReadInt("Nhập b: ");
                Console.WriteLine($"Trước hoán đổi: a = {a}, b = {b}");
                Swap(ref a, ref b);
                Console.WriteLine($"Sau hoán đổi: a = {a}, b = {b}");
            }
            else if (choice == "2")
            {
                int d = ReadInt("Nhập ước (d): ");
                int n = ReadInt("Nhập số (n): ");
                Console.WriteLine(IsDivisor(d, n) ? $"{d} là ước của {n}." : $"{d} không phải ước của {n}.");
            }
            else if (choice == "3")
            {
                Console.Write("Nhập các số cách nhau bằng dấu cách: ");
                string line = Console.ReadLine();
                var parts = line?.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries) ?? new string[0];
                int[] nums = parts.Select(p => { int.TryParse(p, out int v); return v; }).ToArray();
                int s = SumParams(nums);
                Console.WriteLine("Tổng = " + s);
            }
            else if (choice == "4")
            {
                int N = ReadInt("Nhập N (số phần tử): ");
                Console.Write("Nhập giá trị min (mặc định 0) hoặc Enter: ");
                string minS = Console.ReadLine();
                int min = 0;
                if (!string.IsNullOrWhiteSpace(minS)) int.TryParse(minS, out min);
                Console.Write("Nhập giá trị max (mặc định 100) hoặc Enter: ");
                string maxS = Console.ReadLine();
                int max = 100;
                if (!string.IsNullOrWhiteSpace(maxS)) int.TryParse(maxS, out max);
                arr = GenerateRandomArray(N, min, max);
                Console.WriteLine("Đã tạo mảng ngẫu nhiên:");
                PrintArray(arr);
            }
            else if (choice == "5")
            {
                Console.WriteLine("Mảng hiện tại:");
                PrintArray(arr);
            }
            else if (choice == "6")
            {
                if (arr == null || arr.Length == 0)
                {
                    Console.WriteLine("Mảng rỗng — hãy tạo mảng trước (chức năng 4) hoặc nhập thủ công trong mã.");
                }
                else
                {
                    int x = ReadInt("Nhập X cần tìm: ");
                    int idx = LastIndexOf(arr, x);
                    if (idx == -1) Console.WriteLine("-1 (không tìm thấy)");
                    else Console.WriteLine($"Tìm thấy ở index {idx} (vị trí thứ {idx + 1} theo 1-based).");
                }
            }
            else if (choice == "7")
            {
                PrintPerfectNumbers(arr);
            }
            else if (choice == "8")
            {
                bool desc = IsSortedDescending(arr);
                Console.WriteLine(desc ? "Mảng đã được sắp xếp giảm dần." : "Mảng CHƯA sắp xếp giảm dần.");
            }
            else if (choice == "9")
            {
                if (arr == null || arr.Length == 0)
                    Console.WriteLine("Mảng rỗng — không thể sắp xếp. Hãy tạo mảng trước (chức năng 4).");
                else
                {
                    SortAscending(arr);
                    Console.WriteLine("Mảng sau khi sắp tăng dần:");
                    PrintArray(arr);
                }
            }
            else if (choice == "10")
            {
                Console.WriteLine("Kết thúc chương trình.");
                break;
            }
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ. Chọn lại.");
            }
        }
    }
}
