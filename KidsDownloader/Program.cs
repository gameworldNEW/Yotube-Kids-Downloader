using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== YouTube Kids Downloader (через yt-dlp) ===");
        Console.Write("Type link of video: ");
        string url = Console.ReadLine();

        if (string.IsNullOrEmpty(url)) return;

        try
        {
            // Настраиваем запуск внешней программы yt-dlp.exe
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "yt-dlp.exe";
            
            // Аргументы: -f "best" (лучшее качество), и ссылка
            startInfo.Arguments = "-f \"bestvideo+bestaudio[ext=mp4]/best[ext=mp4]/best\" " + url;
            
            Console.WriteLine("Please wait... if video is ready please, press enter");
            
            // Запускаем процесс и ждем завершения
            using (Process exeProcess = Process.Start(startInfo))
            {
                exeProcess.WaitForExit();
            }

            Console.WriteLine("\nVideo is ready! please enjoy");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: Make sure the yt-dlp.exe file is located next to this program.");
            Console.WriteLine("Error text: " + ex.Message);
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
