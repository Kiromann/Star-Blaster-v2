# 🚀 Star Blaster v2 — Game QA Automation Portfolio

Automated end-to-end functional and UI testing suite for **Star Blaster v2** (a 2D Space Shooter built in Unity), engineered using **AltTester Unity SDK**, **C# (.NET)**, **NUnit**, and **ExtentReports** with **Page Object Model (POM)** architecture.

---

## 🛠️ Tech Stack & Architecture
* **Game Engine:** Unity (2D Space Shooter)
* **Test Automation Framework:** AltTester Unity SDK v2 & AltTester-Driver (C#)
* **Test Runner:** NUnit
* **Design Pattern:** Page Object Model (`MainMenuPage`, `GamePage`, `GameOverPage`)
* **Reporting & Observability:** ExtentReports (`ExtentSparkReporter`) with automatic screenshot capture on every test case execution

---

## 📂 Project Structure
```text
Star-Blaster-v2/
├── Assets/                     # Unity game source code, scenes, and prefabs
├── Packages/                   # Unity package dependencies (including AltTester SDK)
├── ProjectSettings/            # Unity project configuration
└── StarBlasterTests/           # Isolated .NET NUnit Automation Test Project
    ├── Pages/                  # Page Object Model classes per Unity Scene
    │   ├── MainMenuPage.cs     # Locators & actions for MainMenu scene
    │   ├── GamePage.cs         # Locators, movement, combat & boundary helpers for GameScene
    │   └── GameOverPage.cs     # Locators & navigation actions for GameOver scene
    ├── StarBlasterAltTests.cs  # 11 automated test cases + ExtentReports setup
    └── StarBlasterTests.csproj # .NET test project configuration
```

---

## ✅ Automated Test Coverage (11 Test Cases)

| Category | Test Case Name | Verification Objective |
| :--- | :--- | :--- |
| **UI & Navigation** | `MainMenu_DisplaysTitleAndStartButton` | Verifies game title text (`Star Blaster`), `StartButton`, and `QuitButton` presence. |
| **Game Initialization** | `StartButton_LoadsGameAndResetsScore` | Ensures clicking Start loads `GameScene`, spawns `Player`, and resets score to `0000000000`. |
| **Player Controls** | `Player_MovesRightWhenRightArrowIsPressed` | Validates horizontal player movement rightwards upon keyboard input. |
| **Combat Mechanics** | `Player_FiresProjectileWhileFireKeyIsHeld` | Confirms `Player Projectile` instances spawn continuously while holding `Space`. |
| **Scoring System** | `Enemy_DefeatedIncreasesScore` | Verifies score increments (`> 0`) when an enemy (`Enemy(Clone)`) is destroyed. |
| **Game State / HP** | `Player_DefeatedTransitionsToGameOver` | Confirms lethal damage transitions the game smoothly to the `GameOver` scene. |
| **Boundary / Edge Case** | `Player_DoesNotCrossLeftScreenBoundary` | Ensures the player ship is clamped within the left camera viewport edge. |
| **Boundary / Edge Case** | `Player_DoesNotCrossRightScreenBoundary` | Ensures the player ship is clamped within the right camera viewport edge. |
| **Replay Loop** | `GameOver_StartAgainLoadsGameWithZeroScore` | Validates restarting from `GameOver` resets the score and reloads `GameScene`. |
| **Menu Return** | `GameOver_MainMenuButtonReturnsToMainMenu` | Confirms returning from `GameOver` successfully loads `MainMenu`. |
| **Application Exit** | `MainMenu_QuitButtonClosesTheApplication` | *(Explicit)* Verifies clicking `QuitButton` terminates the instrumented build cleanly. |

---

## 📊 Test Execution Report (ExtentReports)
Every test run automatically generates a timestamped HTML report (`LaporanStarBlaster.html`) embedded with full-screen game captures (`GetPNGScreenshot`) for each test case:

> 💡 *Tip: Ganti baris ini dengan screenshot dari `LaporanStarBlaster.html` kamu (misalnya simpan gambar di `docs/report-preview.png` lalu tulis `![Test Report](docs/report-preview.png)`).*

---

## 🚀 How to Run the Tests
1. **Start AltTester Desktop:** Launch AltTester Desktop and ensure the server is running on `ws://127.0.0.1:13000`.
2. **Launch Instrumented Game:** Open the AltTester-instrumented Standalone build of **Star Blaster v2** (or run via `AltTester > AltTester Editor > Play in Editor` in Unity).
3. **Execute Non-Explicit Test Suite:**
   ```bash
   cd StarBlasterTests
   dotnet test
   ```
4. **Execute Explicit Quit Test (Optional Final Step):**
   ```bash
   dotnet test --filter "Name=MainMenu_QuitButtonClosesTheApplication"
   ```
5. **View HTML Report:** Open `StarBlasterTests/bin/Debug/net10.0/Report_<timestamp>/LaporanStarBlaster.html` in any web browser.