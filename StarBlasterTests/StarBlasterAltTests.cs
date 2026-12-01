using System;
using System.IO;
using AltTester.AltTesterSDK.Driver;
using NUnit.Framework;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework.Interfaces;
using StarBlasterTests.Pages;

[TestFixture]
public class StarBlasterAltTests
{
    private AltDriver altDriver;
    private MainMenuPage _mainMenuPage;
    private GamePage _gamePage;
    private GameOverPage _gameOverPage;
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
        _mainMenuPage = new MainMenuPage(altDriver);
        _gamePage = new GamePage(altDriver);
        _gameOverPage = new GameOverPage(altDriver);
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
        _mainMenuPage.Load();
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
        Assert.That(_mainMenuPage.GetTitleText(), Is.EqualTo("Star Blaster"));
        Assert.That(_mainMenuPage.IsStartButtonVisible(), Is.True);
        Assert.That(_mainMenuPage.IsQuitButtonVisible(), Is.True);
    }

    [Test]
    public void StartButton_LoadsGameAndResetsScore()
    {
        StartGame();

        Assert.That(_gamePage.IsPlayerVisible(), Is.True);
        Assert.That(_gamePage.GetScoreText(), Is.EqualTo("0000000000"));
        Assert.That(_gamePage.IsHealthSliderVisible(), Is.True);
    }

    [Test]
    public void Player_MovesRightWhenRightArrowIsPressed()
    {
        StartGame();
        var playerBeforeInput = _gamePage.GetPlayerPosition();

        _gamePage.MovePlayerRight();

        var playerAfterInput = _gamePage.GetPlayerPosition();
        Assert.That(playerAfterInput.x, Is.GreaterThan(playerBeforeInput.x + 0.1f));
    }

    [Test]
    public void Player_FiresProjectileWhileFireKeyIsHeld()
    {
        StartGame();
        var projectileCountBefore = _gamePage.GetProjectileCount();

        _gamePage.HoldFireKey(0.5f);

        var projectileCountAfter = _gamePage.GetProjectileCount();
        Assert.That(projectileCountAfter, Is.GreaterThan(projectileCountBefore));
    }

    [Test]
    public void Enemy_DefeatedIncreasesScore()
    {
        StartGame();
        _gamePage.DefeatFirstEnemy();

        Assert.That(_gamePage.GetScoreValue(), Is.GreaterThan(0));
    }

    [Test]
    public void Player_DefeatedTransitionsToGameOver()
    {
        StartGame();
        _gamePage.DamagePlayer(50);
        _gameOverPage.WaitUntilLoaded();

        Assert.That(_gameOverPage.GetTitleText(), Is.EqualTo(GameOverPage.ExpectedTitleText));
    }

    [Test, Explicit("Menutup aplikasi; jalankan terpisah sebagai tes terakhir.")]
    public void MainMenu_QuitButtonClosesTheApplication()
    {
        string imageName = $"{TestContext.CurrentContext.Test.Name}.png";
        altDriver.GetPNGScreenshot(Path.Combine(_reportFolder, imageName));

        _quitRequested = true;
        _mainMenuPage.ClickQuitWithoutWaiting();
        System.Threading.Thread.Sleep(1000);

        Assert.Throws<AltException>(() => _mainMenuPage.GetTitleText());
    }

    [Test]
    public void Player_DoesNotCrossLeftScreenBoundary()
    {
        StartGame();
        _gamePage.MovePlayerToHorizontalBoundary(AltKeyCode.LeftArrow);

        var playerPosition = _gamePage.GetPlayerPosition();
        float expectedLeftBoundary = _gamePage.CalculateExpectedLeftBoundary();

        Assert.That(playerPosition.x, Is.EqualTo(expectedLeftBoundary).Within(0.1f));
    }

    [Test]
    public void Player_DoesNotCrossRightScreenBoundary()
    {
        StartGame();
        _gamePage.MovePlayerToHorizontalBoundary(AltKeyCode.RightArrow);

        var playerPosition = _gamePage.GetPlayerPosition();
        float expectedRightBoundary = _gamePage.CalculateExpectedRightBoundary();

        Assert.That(playerPosition.x, Is.EqualTo(expectedRightBoundary).Within(0.1f));
    }

    [Test]
    public void GameOver_StartAgainLoadsGameWithZeroScore()
    {
        _gameOverPage.Load();

        _gameOverPage.ClickStartAgain();
        _gamePage.WaitUntilLoaded();

        Assert.That(_gamePage.GetScoreText(), Is.EqualTo("0000000000"));
        Assert.That(_gamePage.IsPlayerVisible(), Is.True);
    }

    [Test]
    public void GameOver_MainMenuButtonReturnsToMainMenu()
    {
        _gameOverPage.Load();

        _gameOverPage.ClickMainMenu();
        _mainMenuPage.WaitUntilLoaded();

        Assert.That(_mainMenuPage.IsStartButtonVisible(), Is.True);
    }

    private void StartGame()
    {
        _mainMenuPage.ClickStart();
        _gamePage.WaitUntilLoaded();
    }
}