using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace randomSayıOyunu // Namespace tanımlanıyor. Programdaki tüm sınıfları ve tipleri bir araya getirir.
{                       // Defining the namespace. It groups all classes and types in the program.

    internal class Program // Programın ana sınıfı. Programın çalışmaya başladığı yer burasıdır.
    {                   // The main class of the program. This is where the program execution starts.

        static void Main(string[] args) // Programın başlangıç noktası olan Main metodu.
        {                           // The Main method, which is the entry point of the program.

            Random rnd = new Random(); // Yeni bir Random sınıfı nesnesi oluşturuluyor. Rastgele sayı üretmek için kullanılır.
                                       // Creating a new Random class object. Used to generate random numbers.

            int toplamPuan = 0;      // Oyuncunun toplam puanını tutan değişken. Başlangıçta 0'a ayarlanır.
                                     // Variable to hold the player's total score. Initialized to 0.

            int oyunSayisi = 0;      // Oynanan oyun sayısını tutan değişken. Başlangıçta 0'a ayarlanır.
                                     // Variable to keep track of the number of games played. Initialized to 0.

            Console.WriteLine("Oyuna Hoşgeldiniz."); // Konsola karşılama mesajı yazdırılır.
                                                     // Prints a welcome message to the console.

            while (true) // Sonsuz bir döngü başlatılır. Kullanıcı 'h' (hayır) girene kadar devam eder.
            {            // Starts an infinite loop. It continues until the user enters 'h' (no).

                Console.Write("Oynamak ister misiniz (e/h)? "); // Kullanıcıya oynamak isteyip istemediği sorulur.
                                                                // Asks the user if they want to play.

                // Kullanıcının girdiği karakteri alır, küçük harfe çevirir ve secim değişkenine atar.
                char secim = char.ToLower(Console.ReadKey().KeyChar);
                // Reads the character entered by the user, converts it to lowercase, and assigns it to the 'secim' variable.

                Console.WriteLine(); // İmleci bir sonraki satıra geçirir (bir önceki Console.ReadKey() satır sonu yapmadığı için).
                                     // Moves the cursor to the next line (since the previous Console.ReadKey() did not end the line).

                if (secim == 'h') // Kullanıcının seçimi 'h' (hayır) ise kontrol edilir.
                    break;        // If the user's choice is 'h' (no), the loop is terminated (break).

                if (secim == 'e') // Kullanıcının seçimi 'e' (evet) ise oyun başlatılır.
                {                 // If the user's choice is 'e' (yes), the game starts.

                    // 1 (dahil) ile 5 (hariç) arasında rastgele bir sayı (1, 2, 3 veya 4) üretilir ve 'top' değişkenine atanır.
                    int top = rnd.Next(1, 5);
                    // A random number (1, 2, 3, or 4) between 1 (inclusive) and 5 (exclusive) is generated and assigned to 'top'.

                    oyunSayisi++; // Oynanan oyun sayısı bir artırılır.
                                  // The count of games played is incremented.

                    if (top == 1 || top == 3) // Çekilen top 1 veya 3 ise kontrol edilir.
                    {                         // Checks if the drawn ball is 1 or 3.

                        toplamPuan += 10; // Toplam puana 10 eklenir.
                                          // 10 is added to the total score.

                        Console.WriteLine("Çekilen top: " + top + " -- 10 puan kazandınız."); // Kazanç mesajı yazdırılır.
                                                                                              // Prints the winning message.
                    }
                    else if (top == 2) // Çekilen top 2 ise kontrol edilir.
                    {                  // Checks if the drawn ball is 2.

                        toplamPuan -= 8; // Toplam puandan 8 çıkarılır.
                                         // 8 is subtracted from the total score.

                        Console.WriteLine("Çekilen top: 2 -- 8 puan kaybettiniz."); // Kayıp mesajı yazdırılır.
                                                                                    // Prints the losing message.
                    }
                    else if (top == 4) // Çekilen top 4 ise kontrol edilir.
                    {                  // Checks if the drawn ball is 4.

                        toplamPuan -= 12; // Toplam puandan 12 çıkarılır.
                                          // 12 is subtracted from the total score.

                        Console.WriteLine("Çekilen top: 4 -- 12 puan kaybettiniz."); // Kayıp mesajı yazdırılır.
                                                                                     // Prints the losing message.
                    }
                }
                else // Kullanıcı 'e' veya 'h' dışında bir şey girerse.
                {    // If the user enters something other than 'e' or 'h'.

                    Console.WriteLine("Lütfen 'e' veya 'h' giriniz."); // Geçersiz giriş mesajı yazdırılır.
                                                                       // Prints the invalid input message.
                }
            } // 'while' döngüsü sonu.
              // End of the 'while' loop.

            Console.WriteLine("\nToplam oynanan oyun: " + oyunSayisi); // Toplam oynanan oyun sayısını yazdırır.
                                                                       // Prints the total number of games played.

            Console.WriteLine("Toplam puan: " + toplamPuan); // Son toplam puanı yazdırır.
                                                             // Prints the final total score.

            Console.ReadKey(); // Programın hemen kapanmasını engellemek için bir tuşa basılmasını bekler.
                               // Waits for a key press to prevent the program from closing immediately.
        } // 'Main' metodu sonu.
          // End of the 'Main' method.
    }
} // Namespace sonu.
  // End of the namespace.
