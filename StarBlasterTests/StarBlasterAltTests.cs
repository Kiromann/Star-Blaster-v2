using System;
using System.IO;
using System.Threading;
using AltTester.AltTesterSDK.Driver;
using NUnit.Framework;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework.Interfaces;

[TestFixture]
public class StarBlasterAltTests
{
    private const double SceneTimeoutSeconds = 15;
    private const float CameraOrthographicSize = 10f;
    private AltDriver altDriver;
    private static ExtentReports _extent;
    private ExtentTest _test;
    private static string _reportFolder;
    private bool _quitRequested;

    [OneTimeSetUp]
    public void ConnectToGameAndSetupReport()
    {
        // 1. Siapkan folder dan file laporan HTML
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        _reportFolder = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"Report_{timestamp}");
        Directory.CreateDirectory(_reportFolder);

        var htmlReporter = new ExtentSparkReporter(Path.Combine(_reportFolder, "LaporanStarBlaster.html"));
        htmlReporter.Config.DocumentTitle = "Laporan Automation Test - Star Blaster";
        htmlReporter.Config.ReportName = "Hasil Pengujian AltTester";

        _extent = new ExtentReports();
        _extent.AttachReporter(htmlReporter);

        // 2. Hubungkan ke game
        altDriver = new AltDriver();
    }

    [OneTimeTearDown]
    public void DisconnectAndSaveReport()
    {
        // 1. Putuskan koneksi ke game
        if (altDriver != null && !_quitRequested)
        {
            altDriver.Stop();
        }

        // 2. Simpan dan tutup laporan HTML
        if (_extent != null)
        {
            _extent.Flush();
        }
    }

    [SetUp]
    public void LoadMainMenuAndStartReport()
    {
        // 1. Catat nama test case ke laporan
        _test = _extent.CreateTest(TestContext.CurrentContext.Test.Name);
        _quitRequested = false;

        // 2. Muat ulang MainMenu sebelum tiap tes
        altDriver.LoadScene("MainMenu");
        altDriver.WaitForCurrentSceneToBe("MainMenu", SceneTimeoutSeconds);
    }

    [TearDown]
    public void CaptureScreenshotAndResetInput()
    {
        string testName = TestContext.CurrentContext.Test.Name;
        string imageName = $"{testName}.png";

        if (_quitRequested)
        {
            LogTestResult(imageName);
            return;
        }

        try
        {
            // 1. Ambil foto layar game sebelum input di-reset
            string imagePath = Path.Combine(_reportFolder, imageName);

            altDriver.GetPNGScreenshot(imagePath);
            LogTestResult(imageName);
        }
        finally
        {
            // 2. Reset input agar tidak nyangkut ke tes berikutnya
            altDriver.ResetInput();
        }
    }

    private void LogTestResult(string imageName)
    {
        var screenshot = MediaEntityBuilder.CreateScreenCaptureFromPath(imageName).Build();
        var status = TestContext.CurrentContext.Result.Outcome.Status;

        if (status == TestStatus.Passed)
        {
            _test.Pass("Test berhasil dijalankan.", screenshot);
        }
        else
        {
            string errorMessage = TestContext.CurrentContext.Result.Message;
            _test.Fail($"Test gagal: {errorMessage}", screenshot);
        }
    }

    [Test]
    public void MainMenu_DisplaysTitleAndStartButton()
    {
        Assert.That(altDriver.FindObject(By.NAME, "Title").GetText(), Is.EqualTo("Star Blaster"));
        Assert.That(altDriver.FindObject(By.NAME, "StartButton"), Is.Not.Null);
        Assert.That(altDriver.FindObject(By.NAME, "QuitButton"), Is.Not.Null);
    }

    [Test]
    public void StartButton_LoadsGameAndResetsScore()
    {
        altDriver.FindObject(By.NAME, "StartButton").Click();
        altDriver.WaitForCurrentSceneToBe("GameScene", SceneTimeoutSeconds);

        Assert.That(altDriver.FindObject(By.NAME, "Player"), Is.Not.Null);
        Assert.That(altDriver.FindObject(By.NAME, "ScoreText").GetText(), Is.EqualTo("0000000000"));
        Assert.That(altDriver.FindObject(By.NAME, "HPSlider"), Is.Not.Null);
    }

    [Test]
    public void Player_MovesRightWhenRightArrowIsPressed()
    {
        StartGame();
        var playerBeforeInput = altDriver.FindObject(By.NAME, "Player").GetWorldPosition();

        altDriver.PressKey(AltKeyCode.RightArrow, duration: 0.3f);

        var playerAfterInput = altDriver.FindObject(By.NAME, "Player").GetWorldPosition();
        Assert.That(playerAfterInput.x, Is.GreaterThan(playerBeforeInput.x + 0.1f));
    }

    [Test]
    public void Player_FiresProjectileWhileFireKeyIsHeld()
    {
        StartGame();
        var projectileCountBefore = altDriver.FindObjectsWhichContain(By.NAME, "Player Projectile").Count;

        altDriver.KeyDown(AltKeyCode.Space);
        try
        {
            Thread.Sleep(500);
        }
        finally
        {
            altDriver.KeyUp(AltKeyCode.Space);
        }

        var projectileCountAfter = altDriver.FindObjectsWhichContain(By.NAME, "Player Projectile").Count;
        Assert.That(projectileCountAfter, Is.GreaterThan(projectileCountBefore));
    }

    [Test]
    public void Enemy_DefeatedIncreasesScore()
    {
        StartGame();

        // Langsung cari Enemy(Clone) atau Enemy Tank(Clone) dengan interval cepat (0.1 detik)
        var enemy = altDriver.WaitForObject(
            By.NAME,
            "Enemy(Clone)",
            enabled: false,
            timeout: SceneTimeoutSeconds,
            interval: 0.1);

        // Berikan damage besar agar langsung hancur dan menambah skor
        enemy.CallComponentMethod<string>(
            "Health",
            "TakeDamage",
            "Assembly-CSharp",
            new object[] { 999 },
            new[] { "System.Int32" });

        altDriver.WaitForObjectNotBePresent(By.ID, enemy.id.ToString(), timeout: SceneTimeoutSeconds);

        string currentScore = altDriver.FindObject(By.NAME, "ScoreText").GetText();
        Assert.That(int.Parse(currentScore), Is.GreaterThan(0));
    }

    [Test]
    public void Player_DefeatedTransitionsToGameOver()
    {
        StartGame();
        var player = altDriver.WaitForObject(By.NAME, "Player", timeout: SceneTimeoutSeconds);

        player.CallComponentMethod<string>(
            "Health",
            "TakeDamage",
            "Assembly-CSharp",
            new object[] { 50 },
            new[] { "System.Int32" });

        altDriver.WaitForCurrentSceneToBe("GameOver", SceneTimeoutSeconds);
        Assert.That(altDriver.FindObject(By.NAME, "Title").GetText(), Is.EqualTo("GAME OVER"));
    }

    [Test, Explicit("Menutup aplikasi; jalankan terpisah sebagai tes terakhir.")]
    public void MainMenu_QuitButtonClosesTheApplication()
    {
        string imageName = $"{TestContext.CurrentContext.Test.Name}.png";
        altDriver.GetPNGScreenshot(Path.Combine(_reportFolder, imageName));

        _quitRequested = true;
        altDriver.FindObject(By.NAME, "QuitButton").Click(wait: false);
        Thread.Sleep(1000);

        Assert.Throws<AltException>(() => altDriver.GetCurrentScene());
    }

    [Test]
    public void Player_DoesNotCrossLeftScreenBoundary()
    {
        StartGame();
        MovePlayerToHorizontalBoundary(AltKeyCode.LeftArrow);

        var playerPosition = altDriver.FindObject(By.NAME, "Player").GetWorldPosition();
        var screenSize = altDriver.GetApplicationScreenSize();
        float expectedLeftBoundary = -CameraOrthographicSize * screenSize.x / screenSize.y + 1f;

        Assert.That(playerPosition.x, Is.EqualTo(expectedLeftBoundary).Within(0.1f));
    }

    [Test]
    public void Player_DoesNotCrossRightScreenBoundary()
    {
        StartGame();
        MovePlayerToHorizontalBoundary(AltKeyCode.RightArrow);

        var playerPosition = altDriver.FindObject(By.NAME, "Player").GetWorldPosition();
        var screenSize = altDriver.GetApplicationScreenSize();
        float expectedRightBoundary = CameraOrthographicSize * screenSize.x / screenSize.y - 1f;

        Assert.That(playerPosition.x, Is.EqualTo(expectedRightBoundary).Within(0.1f));
    }

    [Test]
    public void GameOver_StartAgainLoadsGameWithZeroScore()
    {
        LoadGameOver();

        altDriver.FindObject(By.NAME, "StartButton").Click();
        altDriver.WaitForCurrentSceneToBe("GameScene", SceneTimeoutSeconds);

        Assert.That(altDriver.FindObject(By.NAME, "ScoreText").GetText(), Is.EqualTo("0000000000"));
        Assert.That(altDriver.FindObject(By.NAME, "Player"), Is.Not.Null);
    }

    [Test]
    public void GameOver_MainMenuButtonReturnsToMainMenu()
    {
        LoadGameOver();

        altDriver.FindObject(By.NAME, "QuitButton").Click();
        altDriver.WaitForCurrentSceneToBe("MainMenu", SceneTimeoutSeconds);

        Assert.That(altDriver.FindObject(By.NAME, "StartButton"), Is.Not.Null);
    }

    private void StartGame()
    {
        altDriver.FindObject(By.NAME, "StartButton").Click();
        altDriver.WaitForCurrentSceneToBe("GameScene", SceneTimeoutSeconds);
        altDriver.WaitForObject(By.NAME, "Player", timeout: SceneTimeoutSeconds);
    }

    private void LoadGameOver()
    {
        altDriver.LoadScene("GameOver");
        altDriver.WaitForCurrentSceneToBe("GameOver", SceneTimeoutSeconds);
        altDriver.WaitForObject(By.NAME, "StartButton", timeout: SceneTimeoutSeconds);
    }

    private void MovePlayerToHorizontalBoundary(AltKeyCode direction)
    {
        altDriver.KeyDown(direction);
        try
        {
            Thread.Sleep(2500);
        }
        finally
        {
            altDriver.KeyUp(direction);
        }
    }
}