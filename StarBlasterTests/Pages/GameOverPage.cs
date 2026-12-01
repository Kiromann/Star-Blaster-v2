using AltTester.AltTesterSDK.Driver;

namespace StarBlasterTests.Pages;

public sealed class GameOverPage
{
    public const string ExpectedTitleText = "GAME OVER";

    private const string SceneName = "GameOver";
    private const string TitleLocator = "Title";
    private const string StartButtonLocator = "StartButton";
    private const string QuitButtonLocator = "QuitButton";
    private const double SceneTimeoutSeconds = 15;

    private readonly AltDriver _altDriver;

    public GameOverPage(AltDriver altDriver)
    {
        _altDriver = altDriver ?? throw new ArgumentNullException(nameof(altDriver));
    }

    public void Load()
    {
        _altDriver.LoadScene(SceneName);
        WaitUntilLoaded();
    }

    public void WaitUntilLoaded()
    {
        _altDriver.WaitForCurrentSceneToBe(SceneName, SceneTimeoutSeconds);
        _altDriver.WaitForObject(By.NAME, TitleLocator, timeout: SceneTimeoutSeconds);
        _altDriver.WaitForObject(By.NAME, StartButtonLocator, timeout: SceneTimeoutSeconds);
    }

    public string GetTitleText()
    {
        return _altDriver.FindObject(By.NAME, TitleLocator).GetText();
    }

    public void ClickStartAgain()
    {
        _altDriver.FindObject(By.NAME, StartButtonLocator).Click();
    }

    public void ClickMainMenu()
    {
        _altDriver.FindObject(By.NAME, QuitButtonLocator).Click();
    }
}
