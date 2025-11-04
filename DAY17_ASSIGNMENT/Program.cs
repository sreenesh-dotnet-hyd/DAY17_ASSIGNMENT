using System.Diagnostics;
using System.Net.Http;

namespace DAY17_ASSIGNMENT
{
    internal class Program
    { public static string folderPath = "C:\\Users\\Sreenesh.Reddy\\source\\practice_repos\\DAY17_ASSIGNMENT\\DAY17_ASSIGNMENT\\Images\\";
        public async static Task DownloadImage(string url, string fileName)
        {


            Console.WriteLine("Downloading image:"+fileName);
            try
            {
                using (HttpClient client = new HttpClient())
                {

                    var imageData = await client.GetByteArrayAsync(url);
                    await File.WriteAllBytesAsync(folderPath + fileName+".jpeg", imageData);
                    Console.WriteLine("Image downloaded:"+fileName);
                }

            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            

        }
        static async Task Main(string[] args)
        {
            string downloadUrl = "https://mma.prnasia.com/media2/2065160/Encora_Anand_Birje.jpg?p=medium600";
            string url2 = "https://tse1.mm.bing.net/th/id/OIP.WGBlclj2dwIjq_Nod2_BvQHaKd?w=576&h=814&rs=1&pid=ImgDetMain&o=7&rm=3";
            string url3 = "https://alkhaleejtoday.co/content/uploads/2024/03/07/f6c880f11d.jpg";
            string url4 = "https://tse4.mm.bing.net/th/id/OIP.sT13W7EnRLyJaVuxRpfUkwHaHd?w=476&h=480&rs=1&pid=ImgDetMain&o=7&rm=3";
            string url5 = "https://tse2.mm.bing.net/th/id/OIP.g17UyIxsBB4w5zoAdHWSEQHaIX?w=563&h=636&rs=1&pid=ImgDetMain&o=7&rm=3";

            Task img1 = DownloadImage(downloadUrl, "image1");
            Task img2 =  DownloadImage(url2, "image2");
            Task img3 =  DownloadImage(url3, "image3");
            Task img4 = DownloadImage(url4, "image4");
            Task img5 =  DownloadImage(url5, "image5");

            Stopwatch sw = Stopwatch.StartNew();
            sw.Start();

            await Task.WhenAll(img1, img2, img3, img4, img5);
            sw.Stop();

            Console.WriteLine("Time elapsed:"+Math.Round(sw.Elapsed.TotalSeconds,3)+" seconds.");



        }
    }
}
