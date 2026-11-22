namespace FlappyBird
{
    /// <summary>
    /// En yüksek skoru (rekor) bir metin dosyasında saklar.
    /// Dosya: %AppData%\YMH219-FlappyBird\rekor.txt (içinde sadece tek bir sayı vardır).
    /// </summary>
    public class HighScoreStore
    {
        private readonly string _filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-FlappyBird", "rekor.txt");

        /// <summary>Şimdiye kadarki en yüksek skor.</summary>
        public int BestScore { get; private set; }

        /// <summary>Rekoru dosyadan okur. Dosya yoksa rekor 0 kalır.</summary>
        public void Load()
        {
            if (!File.Exists(_filePath))
                return;

            string text = File.ReadAllText(_filePath).Trim();
            if (int.TryParse(text, out int score))
                BestScore = score;
        }

        /// <summary>
        /// Skor rekordan büyükse yeni rekor olarak dosyaya yazar.
        /// Yeni rekor kırıldıysa true döner.
        /// </summary>
        public bool Save(int score)
        {
            if (score <= BestScore)
                return false;

            BestScore = score;
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, score.ToString());
            return true;
        }
    }
}
