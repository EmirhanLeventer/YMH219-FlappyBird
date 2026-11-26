using System.Drawing.Drawing2D;

namespace FlappyBird
{
    /// <summary>
    /// Oyun ekranını çizer: arka plan, borular, zemin, kuş ve ekran yazıları.
    /// Görseller Assets klasöründeki PNG dosyalarından yüklenir.
    /// Oyun mantığına dokunmaz; GameEngine'deki değerleri yalnızca okur.
    /// </summary>
    public class GameRenderer : IDisposable
    {
        /// <summary>Boru resminin ekranda çizilen yüksekliği (boru.png 250 px x 2).</summary>
        private const float PipeImageHeight = 500f;

        private readonly Image? _backgroundImage;
        private readonly Image? _birdImage;
        private readonly Image? _pipeImage;      // ağzı yukarı bakan boru (alt boru)
        private readonly Image? _pipeTopImage;   // aynı resmin ters çevrilmişi (üst boru)
        private readonly Image? _groundImage;

        private readonly Font _scoreFont = new Font("Segoe UI", 36f, FontStyle.Bold);
        private readonly Font _messageFont = new Font("Segoe UI", 16f, FontStyle.Bold);
        private readonly Font _smallFont = new Font("Segoe UI", 12f, FontStyle.Bold);

        public GameRenderer()
        {
            _backgroundImage = LoadImage("arkaplan.png");
            _birdImage = LoadImage("kus.png");
            _pipeImage = LoadImage("boru.png");
            _groundImage = LoadImage("zemin.png");

            if (_pipeImage != null)
            {
                _pipeTopImage = (Image)_pipeImage.Clone();
                _pipeTopImage.RotateFlip(RotateFlipType.RotateNoneFlipY);
            }
        }

        /// <summary>Assets klasöründen resim yükler; dosya yoksa veya bozuksa null döner.</summary>
        private static Image? LoadImage(string fileName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Assets", fileName);
            if (!File.Exists(path))
                return null;

            try
            {
                return Image.FromFile(path);
            }
            catch (OutOfMemoryException) // GDI+ bozuk resim dosyasında bu hatayı verir
            {
                return null;
            }
        }

        public void Draw(Graphics g, GameEngine game, int bestScore, bool isNewRecord)
        {
            // Küçük piksel çizimler büyütülünce bulanıklaşmasın.
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawBackground(g);

            foreach (var pipe in game.Pipes)
                DrawPipe(g, pipe);

            DrawGround(g, game.GroundOffset);
            DrawBird(g, game.Bird);

            DrawCenteredText(g, game.Score.ToString(), _scoreFont, 30f);
            DrawCenteredText(g, $"Seviye {game.Level}", _smallFont, 95f);

            if (game.State == GameState.Ready)
                DrawCenteredText(g, "Başlamak için SPACE / ↑ tuşuna bas", _messageFont, 200f);
            else if (game.State == GameState.GameOver)
                DrawGameOver(g, game, bestScore, isNewRecord);
        }

        private void DrawBackground(Graphics g)
        {
            if (_backgroundImage != null)
                g.DrawImage(_backgroundImage, 0f, 0f, GameEngine.FieldWidth, GameEngine.GroundY);
            else
                g.FillRectangle(Brushes.SkyBlue, 0f, 0f, GameEngine.FieldWidth, GameEngine.GroundY);
        }

        /// <summary>
        /// Boru resmi uzun çizilir: alt borunun fazlası zeminin arkasında,
        /// üst borunun fazlası ekranın üstünde kalır.
        /// </summary>
        private void DrawPipe(Graphics g, PipePair pipe)
        {
            if (_pipeImage == null || _pipeTopImage == null)
            {
                g.FillRectangle(Brushes.ForestGreen, pipe.TopRect);
                g.FillRectangle(Brushes.ForestGreen, pipe.BottomRect);
                return;
            }

            g.DrawImage(_pipeTopImage, pipe.X, pipe.GapY - PipeImageHeight, PipePair.Width, PipeImageHeight);
            g.DrawImage(_pipeImage, pipe.X, pipe.BottomRect.Y, PipePair.Width, PipeImageHeight);
        }

        /// <summary>Zemin resmi yan yana döşenir ve GroundOffset kadar sola kaydırılır.</summary>
        private void DrawGround(Graphics g, float offset)
        {
            if (_groundImage == null)
            {
                g.FillRectangle(Brushes.Peru, 0f, GameEngine.GroundY, GameEngine.FieldWidth, GameEngine.GroundHeight);
                return;
            }

            // Parçalar tam sayı piksellere çizilir; yoksa aralarında ince çizgiler görünür.
            for (int x = -(int)offset; x < GameEngine.FieldWidth; x += (int)GameEngine.GroundTileWidth)
                g.DrawImage(_groundImage, x, (int)GameEngine.GroundY, (int)GameEngine.GroundTileWidth, GameEngine.GroundHeight);
        }

        /// <summary>Kuşu çizer. Hıza göre burnunu yukarı/aşağı eğer.</summary>
        private void DrawBird(Graphics g, Bird bird)
        {
            // Hız -450..700 aralığında, açı yaklaşık -25..+60 derece olacak şekilde ölçeklenir.
            float angle = Math.Clamp(bird.VelocityY / 10f, -25f, 60f);

            var state = g.Save();
            g.TranslateTransform(bird.X + Bird.Width / 2f, bird.Y + Bird.Height / 2f); // kuşun merkezine taşı
            g.RotateTransform(angle);

            var rect = new RectangleF(-Bird.Width / 2f, -Bird.Height / 2f, Bird.Width, Bird.Height);
            if (_birdImage != null)
                g.DrawImage(_birdImage, rect);
            else
                g.FillEllipse(Brushes.Gold, rect);

            g.Restore(state);
        }

        /// <summary>Oyun bitince ekranın ortasına yarı saydam bir bilgi kutusu çizer.</summary>
        private void DrawGameOver(Graphics g, GameEngine game, int bestScore, bool isNewRecord)
        {
            var box = new RectangleF(60f, 190f, GameEngine.FieldWidth - 120f, 210f);

            using (var background = new SolidBrush(Color.FromArgb(190, 30, 30, 40)))
                g.FillRectangle(background, box);
            using (var border = new Pen(Color.White, 2f))
                g.DrawRectangle(border, box.X, box.Y, box.Width, box.Height);

            DrawCenteredText(g, "GAME OVER", _scoreFont, box.Y + 15f);
            DrawCenteredText(g, $"Skor: {game.Score}    Rekor: {bestScore}", _messageFont, box.Y + 85f);

            if (isNewRecord)
                DrawCenteredText(g, "YENİ REKOR!", _messageFont, box.Y + 118f);

            DrawCenteredText(g, "Yeniden: R / Enter ya da Yeni Oyun", _smallFont, box.Y + 160f);
        }

        /// <summary>Metni yatayda ortalar; okunabilmesi için arkasına koyu gölge çizer.</summary>
        private static void DrawCenteredText(Graphics g, string text, Font font, float y)
        {
            SizeF size = g.MeasureString(text, font);
            float x = (GameEngine.FieldWidth - size.Width) / 2f;

            using var shadow = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
            g.DrawString(text, font, shadow, x + 2f, y + 2f);
            g.DrawString(text, font, Brushes.White, x, y);
        }

        /// <summary>Resimler ve yazı tipleri Windows kaynağıdır; pencere kapanınca serbest bırakılır.</summary>
        public void Dispose()
        {
            _backgroundImage?.Dispose();
            _birdImage?.Dispose();
            _pipeImage?.Dispose();
            _pipeTopImage?.Dispose();
            _groundImage?.Dispose();
            _scoreFont.Dispose();
            _messageFont.Dispose();
            _smallFont.Dispose();
        }
    }
}
