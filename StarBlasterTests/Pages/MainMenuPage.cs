using AltTester.AltTesterSDK.Driver;

namespace StarBlasterTests.Pages;

public sealed class MainMenuPage
{
    private const string SceneName = "MainMenu";
    private const string TitleLocator = "Title";
    private const string StartButtonLocator = "StartButton";
    private const string QuitButtonLocator = "QuitButton";
    private const double SceneTimeoutSeconds = 15;

    private readonly AltDriver _altDriver;

    public MainMenuPage(AltDriver altDriver)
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
    }

    public string GetTitleText()
    {
        return _altDriver.FindObject(By.NAME, TitleLocator).GetText();
    }

    public bool IsStartButtonVisible()
    {
        return _altDriver.FindObjects(By.NAME, StartButtonLocator).Count > 0;
    }

    public bool IsQuitButtonVisible()
    {
        return _altDriver.FindObjects(By.NAME, QuitButtonLocator).Count > 0;
    }

    public void ClickStart()
    {
        _altDriver.FindObject(By.NAME, StartButtonLocator).Click();
    }

    public void ClickQuitWithoutWaiting()
    {
        _altDriver.FindObject(By.NAME, QuitButtonLocator).Click(wait: false);
    }
}
