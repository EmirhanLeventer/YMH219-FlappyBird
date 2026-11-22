using System.Diagnostics;

namespace FlappyBird;

/// <summary>
/// Ana pencere. Yalnızca arayüz işleri yapar:
/// Timer ile oyun döngüsünü çalıştırır, klavye olaylarını oyuna iletir ve ekranı çizdirir.
/// Oyun kuralları GameEngine sınıfındadır.
/// </summary>
public partial class MainForm : Form
{
    /// <summary>Bilgisayar takılırsa kuşun "ışınlanmaması" için tek adımdaki en büyük süre.</summary>
    private const float MaxDeltaSeconds = 0.05f;

    private readonly GameEngine _game = new GameEngine();
    private readonly GameRenderer _renderer = new GameRenderer();
    private readonly HighScoreStore _highScore = new HighScoreStore();

    /// <summary>Son biten oyunda rekor kırıldı mı? (Game Over ekranında gösterilir)</summary>
    private bool _isNewRecord;

    /// <summary>İki Tick arasında geçen gerçek süreyi ölçer.</summary>
    private readonly Stopwatch _stopwatch = new Stopwatch();

    public MainForm()
    {
        InitializeComponent();

        // Oyun motoru bir şey değiştiğinde haber verir, form da etiketleri günceller.
        _game.ScoreChanged += (s, e) => UpdateInfoLabels();
        _game.StateChanged += Game_StateChanged;

        // Pencere kapanınca resimler bellekten bırakılır.
        FormClosed += (s, e) => _renderer.Dispose();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            _highScore.Load();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Rekor dosyası okunamadı: " + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        UpdateInfoLabels();
        _stopwatch.Start();
        gameTimer.Start();
        gamePanel.Focus();
    }

    /// <summary>Oyun bittiğinde skor rekordan büyükse dosyaya kaydedilir.</summary>
    private void Game_StateChanged(object? sender, EventArgs e)
    {
        if (_game.State == GameState.GameOver)
        {
            try
            {
                _isNewRecord = _highScore.Save(_game.Score);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rekor kaydedilemedi: " + ex.Message, "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        else
        {
            _isNewRecord = false;
        }

        UpdateInfoLabels();
    }

    /// <summary>Üst bilgi çubuğundaki skor, hız ve durum yazılarını oyundaki değerlerle eşitler.</summary>
    private void UpdateInfoLabels()
    {
        lblScore.Text = $"Skor: {_game.Score}  Rekor: {_highScore.BestScore}";
        lblSpeed.Text = $"Hız: {_game.Speed:0}";
        lblSpeed.Left = lblScore.Right + 12;

        switch (_game.State)
        {
            case GameState.Ready:
                lblState.Text = "● HAZIR";
                lblState.ForeColor = Color.Gold;
                break;
            case GameState.Playing:
                lblState.Text = "● OYUNDA";
                lblState.ForeColor = Color.LightGreen;
                break;
            case GameState.GameOver:
                lblState.Text = "● OYUN BİTTİ";
                lblState.ForeColor = Color.Tomato;
                break;
        }

        lblState.Left = lblSpeed.Right + 12;
    }

    /// <summary>Oyunu baştan başlatır (Yeni Oyun butonu ve R / Enter tuşu).</summary>
    private void StartNewGame()
    {
        _game.Reset();
        gamePanel.Focus(); // Butona tıklandıktan sonra klavye odağı oyuna dönsün.
        gamePanel.Invalidate();
    }

    private void btnNewGame_Click(object? sender, EventArgs e)
    {
        StartNewGame();
    }

    /// <summary>
    /// Oyun döngüsü: Timer her tetiklendiğinde geçen süre ölçülür,
    /// oyun bu süre kadar ilerletilir ve ekran yeniden çizdirilir.
    /// </summary>
    private void gameTimer_Tick(object? sender, EventArgs e)
    {
        float deltaSeconds = (float)_stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        _game.Update(Math.Min(deltaSeconds, MaxDeltaSeconds));
        gamePanel.Invalidate(); // Paint olayını tetikler
    }

    private void gamePanel_Paint(object? sender, PaintEventArgs e)
    {
        // Ekran ölçeği (DPI) farklıysa çizimi panel boyutuna göre büyüt/küçült.
        e.Graphics.ScaleTransform(gamePanel.ClientSize.Width / (float)GameEngine.FieldWidth,
                                  gamePanel.ClientSize.Height / (float)GameEngine.FieldHeight);
        _renderer.Draw(e.Graphics, _game, _highScore.BestScore, _isNewRecord);
    }

    /// <summary>
    /// KeyPreview = true olduğu için hangi kontrol odakta olursa olsun tuşlar önce buraya gelir.
    /// </summary>
    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
        {
            _game.Flap();
            e.Handled = true;
            e.SuppressKeyPress = true; // Tuş başka kontrole (ör. butona) ulaşmasın.
        }
        else if (e.KeyCode == Keys.R || (e.KeyCode == Keys.Enter && _game.State == GameState.GameOver))
        {
            StartNewGame();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void gamePanel_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            _game.Flap();
    }
}
