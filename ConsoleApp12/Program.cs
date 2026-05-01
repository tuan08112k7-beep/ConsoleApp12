// See https://aka.ms/new-console-template for more information
//1.Write a C# Sharp program to print Hello and your name in a separate line.
Console.WriteLine("Hello");
Console.WriteLine("Alexandra Abrahmov");
//2. Write a C# Sharp program to print the sum of two numbers.
Console.Write("Nhap so a: ");
float a = float.Parse(Console.ReadLine());
Console.Write("Nhap so b: ");
float b = float.Parse(Console.ReadLine());
float c = a + b;
Console.WriteLine($"Tong cua hai so {a} va {b} là {c}");
//3. Write a C# Sharp program to print the result of dividing two numbers.
Console.Write("Nhap so x: ");
int x = int.Parse(Console.ReadLine());
Console.Write("Nhap so y: ");
int y = int.Parse(Console.ReadLine());
int q = x / y;
int d = x % y;
Console.WriteLine($"{x} chia {y} = {q} du {d}");
//4. Write a C# Sharp program to print the results of the specified operations.
Console.WriteLine("-1+4*6={0}", -1 + 4 * 6);
Console.WriteLine("( 35 + 5 ) % 7 = {0}", (35 + 5) % 7);
Console.WriteLine("14 + -4 * 6 / 11 = {0}", 14 + -4 * 6 / 11);
Console.WriteLine("2 + 15 / 6 * 1 - 7 % 2 = {0}", 2 + 15 / 6 * 1 - 7 % 2);
//5. Swap Two Numbers.
int truoc = 2; int sau = 4;
Console.WriteLine($"Truoc khi hoan doi truoc = {truoc}, sau = {sau}");
int temp = truoc; truoc = sau; sau = temp;
Console.WriteLine($"Sau khi hoan doi truoc = {truoc}, sau = {sau}");
//6. Multiply Three Numbers
Console.Write("Nhap so dau: ");
float first = float.Parse(Console.ReadLine());
Console.Write("Nhap so hai: ");
float second = float.Parse(Console.ReadLine());
Console.Write("Nhap so ba: ");
float third = float.Parse(Console.ReadLine());
float sum = first * second * third;
Console.WriteLine($"Tich cua ba so {first}x{second}x{third}= {sum}");
//7. Arithmetic Operations
Console.Write("Nhap so thu nhat: ");
int f = int.Parse(Console.ReadLine());
Console.Write("Nhap so thu hai: ");
int s = int.Parse(Console.ReadLine());
Console.WriteLine($"{f}+{s}={f + s}");
Console.WriteLine($"{f}-{s}={f - s}");
Console.WriteLine($"{f}*{s}={f * s}");
Console.WriteLine($"{f}/{s}={f / s}");
Console.WriteLine($"{f} mod {s}={f % s}");
//8. Average of Four Numbers
Console.Write("Nhap so dau: ");
float fi = float.Parse(Console.ReadLine());
Console.Write("Nhap so hai: ");
float se = float.Parse(Console.ReadLine());
Console.Write("Nhap so ba: ");
float th = float.Parse(Console.ReadLine());
Console.Write("Nhap so bon: ");
float fo = float.Parse(Console.ReadLine());
Console.WriteLine($"Trung binh cong bon so {fi};{se};{th};{fo} la {(fi + se + th + fo) / 4}");
//9.Specified Formula with Three Numbers
Console.Write("Nhap so dau: ");
int dau = int.Parse(Console.ReadLine());
Console.Write("Nhap so hai: ");
int hai = int.Parse(Console.ReadLine());
Console.Write("Nhap so ba: ");
int cuoi = int.Parse(Console.ReadLine());
Console.WriteLine($"({dau}+{hai}).{cuoi}={(dau + hai) * cuoi} va {dau}.{hai}+{hai}.{cuoi}={dau * hai + hai * cuoi}");
//10. Print Age Message
Console.Write("Nhap do tuoi: ");
int tuoi = int.Parse(Console.ReadLine());
Console.WriteLine($"You look older than {tuoi}");
//11.  Repeat Number in Rows
Console.Write("Nhap mot so: ");
int num = int.Parse(Console.ReadLine());
Console.WriteLine("{0} {0} {0} {0}\n" + "{0}{0}{0}{0}\n" + "{0} {0} {0} {0}\n" + "{0}{0}{0}{0}", num);
//12.Celsius to Kelvin and Fahrenheit
Console.Write("Nhap do Celsius: ");
int ce = int.Parse(Console.ReadLine());
int kelvin = ce + 273;
int fahrenheit = ce * 18 / 10 + 32;
Console.WriteLine($"{ce} do C = {kelvin} K\n" +
    $"{ce} do C = {fahrenheit} F");
//13.Remove Character by Index
Console.Write("Nhap chuoi: ");
string str = Console.ReadLine();
Console.Write("Nhap ki tu xoa: ");
int n = int.Parse(Console.ReadLine());
Console.WriteLine($"Chuoi sau khi xoa: {str.Remove(n, 1)}");
//14.Swap First and Last Characters
Console.Write("Nhap chuoi: ");
string chuoi = Console.ReadLine();
if (chuoi.Length <= 1)
{
    Console.WriteLine($"Chuoi moi la: {chuoi}");
}
else
{
    string fchar = chuoi.Substring(0, 1);
    string lchar = chuoi.Substring(chuoi.Length - 1);
    string mchar = chuoi.Substring(1, chuoi.Length - 2);
    Console.WriteLine($"Chuoi moi la: {lchar + mchar + fchar}");
}
//15. Add First Character to Front and Back
Console.Write("Nhap chuoi: ");
String chu = Console.ReadLine();
Console.Write("Nhap tu them: ");
String them = Console.ReadLine();
Console.WriteLine($"Chuoi moi la: {them + chu + them}");
//16. Sum of Interior Angles in Polygon
Console.Write("Nhap so canh cua da giac: ");
int n88 = int.Parse(Console.ReadLine());
int goc = (n88 - 2) * 180;
Console.WriteLine($"Tong cac goc trong da giac: {goc} do");
//17. Rotate Array Left
Console.Write("Nhap mang 3 phan tu (cach nhau boi khoang trang): ");
int[] arr50 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
int[] rotated = { arr50[1], arr50[2], arr50[0] };
Console.WriteLine($"Mang sau khi xoay trai: [{string.Join(", ", rotated)}]");
//18. Max of First and Last in Array
Console.Write("Nhap mang (cach nhau boi khoang trang): ");
int[] arr51 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
int maxVal = arr51[0] > arr51[arr51.Length - 1] ? arr51[0] : arr51[arr51.Length - 1];
Console.WriteLine($"Gia tri lon nhat giua phan tu dau va cuoi: {maxVal}");
//19. Middle Elements of Three Arrays
Console.Write("Nhap mang 1 (3 phan tu): ");
int[] a1 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
Console.Write("Nhap mang 2 (3 phan tu): ");
int[] a2 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
Console.Write("Nhap mang 3 (3 phan tu): ");
int[] a3 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
int[] midArray = { a1[1], a2[1], a3[1] };
Console.WriteLine($"Mang moi chua cac phan tu o giua: [{string.Join(", ", midArray)}]");
//20. Check Odd Number in Array
Console.Write("Nhap mang (cach nhau boi khoang trang): ");
int[] arr53 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
bool hasOdd = false;
foreach (int n in arr53)
{
    if (n % 2 != 0) { hasOdd = true; break; }
}
Console.WriteLine($"Mang co chua so le khong? {hasOdd}");