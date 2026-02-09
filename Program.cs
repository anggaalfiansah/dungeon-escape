using System;
using System.Text;

namespace DungeonFinalComplete
{
    class Program
    {
        // --- KONFIGURASI DINAMIS ---
        static int ukuranPeta = 10;
        static string[,] peta;
        static Random rand = new Random();

        // Status Player
        static int pX = 1, pY = 1;
        static bool bawaKunci = false;
        static int score = 500;
        static int maxScore = 500;
        static int langkah = 0;
        static string levelName = "EASY";

        // Log & Inventory
        static string pesanLog = "";
        static string[] tas = new string[5];
        static int isiTas = 0;

        // --- ASET EMOJI ---
        const string PLAYER = "😼";
        const string WALL = "🧱";
        const string FLOOR = "  ";
        const string KEY = "🔑";
        const string DOOR = "🚪";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            try { Console.CursorVisible = false; } catch { }

            bool appRunning = true;
            while (appRunning)
            {
                Console.Clear();
                TampilkanJudul();
                Console.WriteLine("\n[ MENU UTAMA ]");
                Console.WriteLine("1. Mulai Petualangan");
                Console.WriteLine("2. Info & Cara Main");
                Console.WriteLine("3. About & Credits"); // Menu Baru
                Console.WriteLine("4. Keluar");
                Console.Write("\nPilihanmu (1-4): ");

                char pilih = Console.ReadKey(true).KeyChar;

                switch (pilih)
                {
                    case '1':
                        PilihKesulitan();
                        MainkanGame();
                        break;
                    case '2': TampilkanInfo(); break;
                    case '3': TampilkanAbout(); break; // Panggil About
                    case '4': appRunning = false; break;
                }
            }
            Console.WriteLine("\nTerima kasih telah bermain! Bye bye.");
        }

        // --- MENU BARU: ABOUT / CREDITS ---
        static void TampilkanAbout()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========================================");
            Console.WriteLine("          ABOUT & CREDITS               ");
            Console.WriteLine("=========================================");
            Console.ResetColor();

            Console.WriteLine("\n[ APLIKASI ]");
            Console.WriteLine("Nama Game   : Dungeon Escape");
            Console.WriteLine("Versi       : 1.0.0 (Final)");
            Console.WriteLine("Dibuat      : C# Console Application");

            Console.WriteLine("\n[ TIM PENGEMBANG ]");
            Console.ForegroundColor = ConsoleColor.Yellow;
            // Ganti data di bawah ini sesuai nama kelompokmu
            Console.WriteLine("1. ANGGA ALFIANSAH  (NIM:  240101010032)");
            Console.WriteLine("2. RISSQI AGUNG RAHMADANI (NIM: 240101010038)");
            Console.WriteLine("3. AINUL HAYATI (NIM: 240101010199)");
            Console.ResetColor();

            Console.WriteLine("\n[ AKADEMIK ]");
            Console.WriteLine("Universitas : Universitas Siber Asia");
            Console.WriteLine("Mata Kuliah : Pemrograman Lanjut");
            Console.WriteLine("Dosen       : Agung Riyadi, S.Kom., M.Kom");

            Console.WriteLine("\n=========================================");
            Console.WriteLine("Tekan sembarang tombol untuk kembali...");
            Console.ReadKey();
        }

        static void PilihKesulitan()
        {
            Console.Clear();
            TampilkanJudul();
            Console.WriteLine("\n[ PILIH TINGKAT KESULITAN ]");
            Console.WriteLine("1. EASY   (10 x 10) - Santai");
            Console.WriteLine("2. MEDIUM (15 x 15) - Menantang");
            Console.WriteLine("3. HARD   (25 x 25) - Peta Raksasa!");
            Console.Write("\nPilihanmu (1-3): ");

            char pilih = Console.ReadKey(true).KeyChar;

            switch (pilih)
            {
                case '2':
                    ukuranPeta = 15; maxScore = 1200; levelName = "MEDIUM"; break;
                case '3':
                    ukuranPeta = 25; maxScore = 3000; levelName = "HARD"; break;
                default:
                    ukuranPeta = 10; maxScore = 500; levelName = "EASY"; break;
            }
        }

        static void MainkanGame()
        {
            ResetGame();
            GenerateMapDungeon();

            bool gameRunning = true;
            while (gameRunning)
            {
                Console.Clear();
                GambarInterface();

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                ConsoleKey key = keyInfo.Key;

                if (key == ConsoleKey.X)
                {
                    gameRunning = false;
                }
                else
                {
                    char arahGerak = ' ';
                    if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) arahGerak = 'W';
                    else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) arahGerak = 'S';
                    else if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A) arahGerak = 'A';
                    else if (key == ConsoleKey.RightArrow || key == ConsoleKey.D) arahGerak = 'D';

                    if (arahGerak != ' ') gameRunning = LogicGerak(arahGerak);
                }
            }
        }

        static void ResetGame()
        {
            peta = new string[ukuranPeta, ukuranPeta];
            pX = 1; pY = 1;
            bawaKunci = false;
            score = maxScore;
            langkah = 0;
            isiTas = 0;
            pesanLog = "Misi: Ambil Kunci 🔑 lalu ke Pintu 🚪";
            Array.Clear(tas, 0, tas.Length);
        }

        static bool LogicGerak(char arah)
        {
            int nX = pX, nY = pY;
            switch (arah)
            {
                case 'W': nX--; break;
                case 'S': nX++; break;
                case 'A': nY--; break;
                case 'D': nY++; break;
            }

            if (peta[nX, nY] == WALL) return true;

            string target = peta[nX, nY];

            if (target == DOOR && !bawaKunci)
            {
                pesanLog = "Pintu Terkunci! Cari 🔑 dulu.";
                return true;
            }

            langkah++;
            score -= 5;

            if (score <= 0)
            {
                score = 0;
                LayarKalah();
                return false;
            }

            if (target == KEY)
            {
                bawaKunci = true;
                pesanLog = "Dapat Kunci! Bonus Score!";
                score += 300;
                UpdateTas("Kunci Emas");
            }
            else if (target == DOOR && bawaKunci)
            {
                LayarMenang();
                return false;
            }
            else
            {
                pesanLog = "Berjalan...";
            }

            peta[pX, pY] = FLOOR;
            pX = nX; pY = nY;
            peta[pX, pY] = PLAYER;

            return true;
        }

        static void GenerateMapDungeon()
        {
            for (int i = 0; i < ukuranPeta; i++)
                for (int j = 0; j < ukuranPeta; j++)
                    peta[i, j] = FLOOR;

            for (int i = 0; i < ukuranPeta; i++)
                for (int j = 0; j < ukuranPeta; j++)
                    if (rand.Next(100) < 30) peta[i, j] = WALL;

            for (int i = 0; i < ukuranPeta; i++)
            {
                peta[0, i] = WALL; peta[ukuranPeta - 1, i] = WALL;
                peta[i, 0] = WALL; peta[i, ukuranPeta - 1] = WALL;
            }

            pX = 1; pY = 1;
            int kX, kY, dX, dY;

            do { kX = rand.Next(1, ukuranPeta - 1); kY = rand.Next(1, ukuranPeta - 1); } while (kX == 1 && kY == 1);
            do { dX = rand.Next(1, ukuranPeta - 1); dY = rand.Next(1, ukuranPeta - 1); } while ((dX == 1 && dY == 1) || (dX == kX && dY == kY));

            BuatJalur(1, 1, kX, kY);
            BuatJalur(kX, kY, dX, dY);

            peta[1, 1] = PLAYER;
            peta[kX, kY] = KEY;
            peta[dX, dY] = DOOR;
        }

        static void BuatJalur(int x1, int y1, int x2, int y2)
        {
            int cX = x1, cY = y1;
            while (cX != x2 || cY != y2)
            {
                if (cX < x2) cX++;
                else if (cX > x2) cX--;
                else if (cY < y2) cY++; else if (cY > y2) cY--;
                peta[cX, cY] = FLOOR;
            }
        }

        static void GambarInterface()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("================================");
            sb.AppendLine($" MODE: {levelName} | SCORE: {score}");
            sb.AppendLine("================================");

            for (int i = 0; i < ukuranPeta; i++)
            {
                for (int j = 0; j < ukuranPeta; j++)
                    sb.Append(peta[i, j]);
                sb.AppendLine();
            }

            sb.AppendLine("--------------------------------");
            sb.AppendLine($"LOG: {pesanLog}");
            sb.Append("TAS: ");
            if (isiTas == 0) sb.Append("(Kosong)");
            else
            {
                for (int i = 0; i < isiTas; i++) sb.Append($"[{tas[i]}] ");
            }
            sb.AppendLine("\n\n[ARROWS/WASD] Gerak  [X] Kembali");

            Console.WriteLine(sb.ToString());
        }

        static void TampilkanJudul()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"
  ____  _   _ _   _  ____ _____ ___  _   _ 
 |  _ \| | | | \ | |/ ___| ____/ _ \| \ | |
 | | | | | | |  \| | |  _|  _|| | | |  \| |
 | |_| | |_| | |\  | |_| | |__| |_| | |\  |
 |____/ \___/|_| \_|\____|_____\___/|_| \_|
            ");
            Console.ResetColor();
            Console.WriteLine("    Tugas 2: Pemrograman Lanjut");
        }

        static void TampilkanInfo()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==========================================");
            Console.WriteLine("        PANDUAN & CARA BERMAIN           ");
            Console.WriteLine("==========================================");
            Console.ResetColor();

            // BAGIAN 1: LEGENDA (Arti Simbol)
            Console.WriteLine("\n[ ARTI SIMBOL ]");
            Console.WriteLine($"  {PLAYER}  : KAMU (Player)");
            Console.WriteLine($"  {KEY}  : KUNCI (Wajib diambil dulu)");
            Console.WriteLine($"  {DOOR}  : PINTU KELUAR (Target Akhir)");
            Console.WriteLine($"  {WALL}  : TEMBOK (Penghalang)");

            // BAGIAN 2: KONTROL
            Console.WriteLine("\n[ KONTROL ]");
            Console.WriteLine("  • Gerak   : Panah (⬅️ ⬆️ ⬇️ ➡️ ) atau W/A/S/D");
            Console.WriteLine("  • Keluar  : Tekan 'X' saat bermain");

            // BAGIAN 3: ATURAN SKOR
            Console.WriteLine("\n[ ATURAN ENERGI/SCORE ]");
            Console.WriteLine("  • Setiap Langkah   : -5 Poin");
            Console.WriteLine("  • Menabrak Tembok  : Tidak berkurang (Aman)");
            Console.WriteLine("  • Dapat Kunci      : +300 Poin (Bonus!)");

            // PERINGATAN KERAS (Merah)
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n[ PERINGATAN ]");
            Console.WriteLine("  JIKA SCORE MENCAPAI 0, KAMU AKAN GAME OVER!");
            Console.ResetColor();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tekan sembarang tombol untuk kembali...");
            Console.ReadKey();
        }

        static void LayarMenang()
        {
            score += 500;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n");
            Console.WriteLine("  🎉🎉🎉 CONGRATULATIONS! 🎉🎉🎉");
            Console.WriteLine($"     KAMU MENAKLUKKAN {levelName}!     ");
            Console.WriteLine("\n================================");
            Console.WriteLine($"  FINAL SCORE : {score}");
            Console.WriteLine($"  TOTAL LANGKAH: {langkah}");
            Console.WriteLine("================================");
            Console.ResetColor();
            Console.ReadKey();
        }

        static void LayarKalah()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\n");
            Console.WriteLine("  💀💀💀 GAME OVER 💀💀💀");
            Console.WriteLine("    ENERGIMU HABIS DI TENGAH JALAN!      ");
            Console.ResetColor();
            Console.ReadKey();
        }

        static void UpdateTas(string item)
        {
            tas[isiTas] = item;
            isiTas++;
            for (int i = 0; i < isiTas - 1; i++)
                for (int j = 0; j < isiTas - i - 1; j++)
                    if (string.Compare(tas[j], tas[j + 1]) > 0)
                    {
                        string temp = tas[j]; tas[j] = tas[j + 1]; tas[j + 1] = temp;
                    }
        }
    }
}