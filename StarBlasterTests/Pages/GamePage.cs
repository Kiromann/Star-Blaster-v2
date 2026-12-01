using System.Globalization;
using System.Threading;
using AltTester.AltTesterSDK.Driver;

namespace StarBlasterTests.Pages;

public sealed class GamePage
{
    private const string SceneName = "GameScene";
    private const string PlayerLocator = "Player";
    private const string ScoreTextLocator = "ScoreText";
    private const string HealthSliderLocator = "HPSlider";
    private const string PlayerProjectileLocator = "Player Projectile";
    private const string EnemyLocator = "Enemy(Clone)";
    private const string HealthComponent = "Health";
    private const string HealthMethod = "TakeDamage";
    private const string GameAssembly = "Assembly-CSharp";
    private const string IntegerParameterType = "System.Int32";
    private const double SceneTimeoutSeconds = 15;
    private const float CameraOrthographicSize = 10f;
    private const float HorizontalBoundaryPadding = 1f;

    private readonly AltDriver _altDriver;

    public GamePage(AltDriver altDriver)
    {
        _altDriver = altDriver ?? throw new ArgumentNullException(nameof(altDriver));
    }

    public void WaitUntilLoaded()
    {
        _altDriver.WaitForCurrentSceneToBe(SceneName, SceneTimeoutSeconds);
        _altDriver.WaitForObject(By.NAME, PlayerLocator, timeout: SceneTimeoutSeconds);
        _altDriver.WaitForObject(By.NAME, ScoreTextLocator, timeout: SceneTimeoutSeconds);
        _altDriver.WaitForObject(By.NAME, HealthSliderLocator, timeout: SceneTimeoutSeconds);
    }

    public bool IsPlayerVisible()
    {
        return _altDriver.FindObjects(By.NAME, PlayerLocator).Count > 0;
    }

    public bool IsHealthSliderVisible()
    {
        return _altDriver.FindObjects(By.NAME, HealthSliderLocator).Count > 0;
    }

    public AltVector3 GetPlayerPosition()
    {
        return _altDriver.FindObject(By.NAME, PlayerLocator).GetWorldPosition();
    }

    public void MovePlayerRight()
    {
        _altDriver.PressKey(AltKeyCode.RightArrow, duration: 0.3f);
    }

    public void MovePlayerToHorizontalBoundary(AltKeyCode direction, float holdDurationSeconds = 2.5f)
    {
        _altDriver.KeyDown(direction);
        try
        {
            Thread.Sleep(TimeSpan.FromSeconds(holdDurationSeconds));
        }
        finally
        {
            _altDriver.KeyUp(direction);
        }
    }

    public void HoldFireKey(float durationSeconds, AltKeyCode fireKey = AltKeyCode.Space)
    {
        _altDriver.KeyDown(fireKey);
        try
        {
            Thread.Sleep(TimeSpan.FromSeconds(durationSeconds));
        }
        finally
        {
            _altDriver.KeyUp(fireKey);
        }
    }

    public int GetProjectileCount()
    {
        return _altDriver.FindObjectsWhichContain(By.NAME, PlayerProjectileLocator).Count;
    }

    public string GetScoreText()
    {
        return _altDriver.FindObject(By.NAME, ScoreTextLocator).GetText();
    }

    public int GetScoreValue()
    {
        return int.Parse(GetScoreText(), CultureInfo.InvariantCulture);
    }

    public void DamagePlayer(int damage)
    {
        var player = _altDriver.WaitForObject(By.NAME, PlayerLocator, timeout: SceneTimeoutSeconds);
        player.CallComponentMethod<string>(
            HealthComponent,
            HealthMethod,
            GameAssembly,
            new object[] { damage },
            new[] { IntegerParameterType });
    }

    public void DefeatFirstEnemy()
    {
        var enemy = _altDriver.WaitForObject(
            By.NAME,
            EnemyLocator,
            enabled: false,
            timeout: SceneTimeoutSeconds,
            interval: 0.1);

        enemy.CallComponentMethod<string>(
            HealthComponent,
            HealthMethod,
            GameAssembly,
            new object[] { 999 },
            new[] { IntegerParameterType });

        _altDriver.WaitForObjectNotBePresent(By.ID, enemy.id.ToString(), timeout: SceneTimeoutSeconds);
    }

    public float CalculateExpectedLeftBoundary()
    {
        var screenSize = _altDriver.GetApplicationScreenSize();
        return -CameraOrthographicSize * screenSize.x / screenSize.y + HorizontalBoundaryPadding;
    }

    public float CalculateExpectedRightBoundary()
    {
        var screenSize = _altDriver.GetApplicationScreenSize();
        return CameraOrthographicSize * screenSize.x / screenSize.y - HorizontalBoundaryPadding;
    }
}
