using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("هيفتح الروابط من 8818 إلى 8918 ...");
        Console.WriteLine("اضغط أي مفتاح لبدء التحميل...");
        Console.ReadKey();

        for (int i = 8818; i <= 8918; i++)
        {
            string url = $"https://codl.99.com/sp_zf/Conquista_v{i}.exe";
            
            Console.WriteLine($"جاري فتح: {url}");
            
            // فتح الرابط في المتصفح الافتراضي (هيبدأ التحميل تلقائيًا لو المتصفح بيحمل الملفات مباشرة)
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true  // مهم جدًا عشان يفتح في المتصفح
            });

            // تأخير بسيط عشان ما يحصلش بلوك من الموقع أو حمل زائد على الجهاز
            Thread.Sleep(1500); // 1.5 ثانية بين كل رابط (تقدر تغير الرقم)
        }

        Console.WriteLine("خلصنا كل الروابط من 8818 إلى 8918!");
        Console.WriteLine("اضغط أي مفتاح للخروج...");
        Console.ReadKey();
    }
}
