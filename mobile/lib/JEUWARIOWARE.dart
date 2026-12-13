import 'package:flame/game.dart';
import 'package:flame/components.dart';
import 'package:flame/events.dart';
import 'package:flutter/material.dart';
import 'dart:math';

// Helper for responsive positioning
class GameDimensions {
  final Vector2 screenSize;

  GameDimensions(this.screenSize);

  double get centerX => screenSize.x / 2;
  double get centerY => screenSize.y / 2;
  double get width => screenSize.x;
  double get height => screenSize.y;

  // Responsive positioning helpers
  Vector2 percent(double x, double y) => Vector2(screenSize.x * x, screenSize.y * y);
  double clampX(double x) => x.clamp(30.0, screenSize.x - 30.0);
}

// Main Game
class MicroGameQuiz extends FlameGame with TapCallbacks {
  late GameState gameState;
  late PlayerData playerData;

  @override
  Future<void> onLoad() async {
    await super.onLoad();

    playerData = PlayerData();
    gameState = GameState.menu;

    // Load main menu
    showMainMenu();
  }
  
  void showMainMenu() {
    children.toList().forEach((child) => child.removeFromParent());
    gameState = GameState.menu;
    add(MainMenuScreen(
      onPlay: startGame,
      onGarage: showGarage,
      onShop: showShop,
      onExit: exitGame,
    ));
  }
  
  void startGame() {
    children.toList().forEach((child) => child.removeFromParent());
    gameState = GameState.playing;
    add(GameScreen(
      playerData: playerData,
      onGameOver: handleGameOver,
    ));
  }
  
  void showGarage() {
    children.toList().forEach((child) => child.removeFromParent());
    gameState = GameState.garage;
    add(GarageScreen(
      playerData: playerData,
      onBack: showMainMenu,
    ));
  }
  
  void showShop() {
    children.toList().forEach((child) => child.removeFromParent());
    gameState = GameState.shop;
    add(ShopScreen(
      playerData: playerData,
      onBack: showMainMenu,
    ));
  }
  
  void handleGameOver(int score, int coins) {
    playerData.addCoins(coins);
    if (score > playerData.highScore) {
      playerData.highScore = score;
    }
    showMainMenu();
  }
  
  void exitGame() {
    // Return to normal (close game)
    gameState = GameState.menu;
  }
}

enum GameState { menu, playing, garage, shop }

// Player Data
class PlayerData {
  String selectedCharacter = 'Wario';
  List<String> ownedCharacters = ['Wario'];
  int coins = 100;
  int highScore = 0;
  
  List<String> availableCharacters = [
    'Wari-o', 'S-onique', 'Prof. Drift-a-Ton', 'Pearto', 'Dr.Vroom', 'H.M Turbocharger', "Splitlaners", 'Drift King'
  ];
  
  Map<String, int> characterPrices = {
    'Wari-o': 0,
    'S-onique': 50,
    'Prof. Drift-a-Ton': 75,
    'Pearto': 100,
    'Dr.Vroom': 60,
    'H.M Turbocharger': 40,
    'Splitlaners': 80,
    'Drift King': 200
  };
  
  void addCoins(int amount) {
    coins += amount;
  }
  
  bool canBuyCharacter(String character) {
    return !ownedCharacters.contains(character) && 
           coins >= (characterPrices[character] ?? 999);
  }
  
  void buyCharacter(String character) {
    if (canBuyCharacter(character)) {
      coins -= characterPrices[character]!;
      ownedCharacters.add(character);
    }
  }
}

// Main Menu Screen
class MainMenuScreen extends PositionComponent with HasGameRef<MicroGameQuiz> {
  final VoidCallback onPlay;
  final VoidCallback onGarage;
  final VoidCallback onShop;
  final VoidCallback onExit;
  
  MainMenuScreen({
    required this.onPlay,
    required this.onGarage,
    required this.onShop,
    required this.onExit,
  });
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    
    size = game.size;
    
    // Title
    add(TextComponent(
      text: 'MICRO QUIZ',
      position: Vector2(size.x / 2, size.y * 0.2),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.yellow,
          fontSize: 48,
          fontWeight: FontWeight.bold,
        ),
      ),
    ));
    
    // High Score
    add(TextComponent(
      text: 'High Score: ${game.playerData.highScore}',
      position: Vector2(size.x / 2, size.y * 0.3),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 20,
        ),
      ),
    ));
    
    // Buttons
    final buttonWidth = 200.0;
    final buttonHeight = 50.0;
    final startY = size.y * 0.45;
    final spacing = 70.0;
    
    add(MenuButton(
      text: 'PLAY',
      position: Vector2(size.x / 2, startY),
      size: Vector2(buttonWidth, buttonHeight),
      color: Colors.green,
      onPressed: onPlay,
    ));
    
    add(MenuButton(
      text: 'GARAGE',
      position: Vector2(size.x / 2, startY + spacing),
      size: Vector2(buttonWidth, buttonHeight),
      color: Colors.blue,
      onPressed: onGarage,
    ));
    
    add(MenuButton(
      text: 'SHOP',
      position: Vector2(size.x / 2, startY + spacing * 2),
      size: Vector2(buttonWidth, buttonHeight),
      color: Colors.purple,
      onPressed: onShop,
    ));
    
    add(MenuButton(
      text: 'EXIT',
      position: Vector2(size.x / 2, startY + spacing * 3),
      size: Vector2(buttonWidth, buttonHeight),
      color: Colors.red,
      onPressed: onExit,
    ));
  }
}

// Menu Button Component
class MenuButton extends PositionComponent with TapCallbacks {
  final String text;
  final Color color;
  final VoidCallback onPressed;
  late RectangleComponent buttonRect;
  late TextComponent buttonText;
  
  MenuButton({
    required this.text,
    required Vector2 position,
    required Vector2 size,
    required this.color,
    required this.onPressed,
  }) : super(
    position: position,
    size: size,
    anchor: Anchor.center,
  ) {
    // Constructor body
  }
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    
    buttonRect = RectangleComponent(
      size: size,
      paint: Paint()..color = color,
      anchor: Anchor.center,
    );
    add(buttonRect);
    
    buttonText = TextComponent(
      text: text,
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 24,
          fontWeight: FontWeight.bold,
        ),
      ),
    );
    add(buttonText);
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    onPressed();
  }
}

// Game Screen (Micro-game manager)
class GameScreen extends PositionComponent with HasGameReference<MicroGameQuiz> {
  final PlayerData playerData;
  final Function(int score, int coins) onGameOver;

  int currentScore = 0;
  int lives = 3;
  int coinsEarned = 0;
  int gamesPlayed = 0;

  GameScreen({
    required this.playerData,
    required this.onGameOver,
  });

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();
    startNextMicroGame();
  }
  
  void startNextMicroGame() {
    // Clear previous game
    children.toList().forEach((child) => child.removeFromParent());
    
    if (lives <= 0) {
      gameOver();
      return;
    }
    
    gamesPlayed++;
    
    // Show HUD
    add(GameHUD(
      score: currentScore,
      lives: lives,
      coins: coinsEarned,
    ));
    
    // Randomly select a micro-game
    final random = Random();
    final gameIndex = random.nextInt(20);
    
    // Add micro-game based on index
    late PositionComponent game;
    
    switch (gameIndex) {
      case 0:
        game = TapRapidGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 1:
        game = CatchFallingGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 2:
        game = AvoidObstaclesGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 3:
        game = MatchColorsGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 4:
        game = SequenceMemoryGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 5:
        game = PopBubblesGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 6:
        game = DrawLineGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 7:
        game = FindOddOneGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 8:
        game = TimingClickGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 9:
        game = MathQuizGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 10:
        game = ShootTargetGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 11:
        game = CatchCorrectGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 12:
        game = BalanceGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 13:
        game = ReactionTimeGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 14:
        game = SortColorsGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 15:
        game = SwipeDirectionGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 16:
        game = GuessHigherLowerGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 17:
        game = ConnectDotsGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 18:
        game = StopTimerGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
      case 19:
        game = CountObjectsGame(onSuccess: handleSuccess, onFailure: handleFailure);
        break;
    }
    
    add(game);
  }
  
  void handleSuccess() {
    currentScore += 100;
    coinsEarned += 10;
    startNextMicroGame();
  }
  
  void handleFailure() {
    lives--;
    startNextMicroGame();
  }
  
  void gameOver() {
    children.toList().forEach((child) => child.removeFromParent());
    
    add(TextComponent(
      text: 'GAME OVER!',
      position: Vector2(size.x / 2, size.y * 0.3),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.red,
          fontSize: 48,
          fontWeight: FontWeight.bold,
        ),
      ),
    ));
    
    add(TextComponent(
      text: 'Score: $currentScore',
      position: Vector2(size.x / 2, size.y * 0.45),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 32,
        ),
      ),
    ));
    
    add(TextComponent(
      text: 'Coins Earned: $coinsEarned',
      position: Vector2(size.x / 2, size.y * 0.55),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.yellow,
          fontSize: 32,
        ),
      ),
    ));
    
    Future.delayed(const Duration(seconds: 3), () {
      onGameOver(currentScore, coinsEarned);
    });
  }
}

// Game HUD
class GameHUD extends PositionComponent {
  final int score;
  final int lives;
  final int coins;
  
  GameHUD({
    required this.score,
    required this.lives,
    required this.coins,
  });
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    
    add(TextComponent(
      text: 'Score: $score',
      position: Vector2(20, 20),
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 20,
        ),
      ),
    ));
    
    add(TextComponent(
      text: 'Lives: ${'❤️' * lives}',
      position: Vector2(20, 50),
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 20,
        ),
      ),
    ));
    
    add(TextComponent(
      text: 'Coins: $coins',
      position: Vector2(20, 80),
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.yellow,
          fontSize: 20,
        ),
      ),
    ));
  }
}

// GAME 1: TAP RAPID - Tap the screen 10 times quickly
class TapRapidGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  int tapsNeeded = 10;
  int currentTaps = 0;
  late TextComponent tapCountText;

  TapRapidGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    // CRITICAL: Set size to receive tap events
    size = game.size;
    position = Vector2.zero();

    final dims = GameDimensions(game.size);

    add(TextComponent(
      text: 'TAP 10 TIMES!',
      position: dims.percent(0.5, 0.2),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 28, fontWeight: FontWeight.bold)),
    ));

    // Create tap counter text once
    tapCountText = TextComponent(
      text: '$currentTaps/$tapsNeeded',
      position: dims.percent(0.5, 0.35),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 48)),
    );
    add(tapCountText);
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    // Update text instead of recreating
    tapCountText.text = '$currentTaps/$tapsNeeded';
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (!completed) {
      currentTaps++;
      if (currentTaps >= tapsNeeded) {
        completed = true;
        onSuccess();
      }
    }
  }
}

// GAME 2: CATCH FALLING - Catch falling objects
class CatchFallingGame extends PositionComponent with TapCallbacks, DragCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  late Vector2 objectPos;
  late Vector2 basketPos;
  double fallSpeed = 100;
  late CircleComponent fallingObject;
  late RectangleComponent basket;

  CatchFallingGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    // CRITICAL: Set size to receive tap/drag events
    size = game.size;
    position = Vector2.zero();

    final dims = GameDimensions(game.size);

    objectPos = dims.percent(0.5, 0.1);
    basketPos = dims.percent(0.5, 0.9);

    add(TextComponent(
      text: 'CATCH IT!',
      position: dims.percent(0.5, 0.05),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 28, fontWeight: FontWeight.bold)),
    ));

    // Create components once
    fallingObject = CircleComponent(radius: 20, position: objectPos, paint: Paint()..color = Colors.red, anchor: Anchor.center);
    add(fallingObject);

    basket = RectangleComponent(size: Vector2(60, 15), position: basketPos, paint: Paint()..color = Colors.blue, anchor: Anchor.center);
    add(basket);
  }

  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    objectPos.y += fallSpeed * dt;

    if (objectPos.y > game.size.y) {
      completed = true;
      onFailure();
    }

    if ((objectPos - basketPos).length < 40) {
      completed = true;
      onSuccess();
    }

    // Update positions instead of recreating
    fallingObject.position = objectPos;
    basket.position = basketPos;
  }

  @override
  void onTapDown(TapDownEvent event) {
    final dims = GameDimensions(game.size);
    basketPos.x = dims.clampX(event.localPosition.x);
  }

  @override
  void onDragUpdate(DragUpdateEvent event) {
    final dims = GameDimensions(game.size);
    basketPos.x = dims.clampX(event.localEndPosition.x);
  }
}

// GAME 3: AVOID OBSTACLES - Dodge moving hazards
class AvoidObstaclesGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  Vector2 playerPos = Vector2(200, 700);
  List<Vector2> obstacles = [Vector2(100, 100), Vector2(300, 150), Vector2(150, 250)];
  late CircleComponent player;
  List<RectangleComponent> obstacleComponents = [];
  
  AvoidObstaclesGame({required this.onSuccess, required this.onFailure});
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    // CRITICAL: Set size to receive tap events
    size = game.size;
    position = Vector2.zero();

    final dims = GameDimensions(game.size);

    add(TextComponent(
      text: 'AVOID!',
      position: dims.percent(0.5, 0.05),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 28, fontWeight: FontWeight.bold)),
    ));

    // Create player once
    player = CircleComponent(radius: 20, position: playerPos, paint: Paint()..color = Colors.green, anchor: Anchor.center);
    add(player);
    
    // Create obstacles once
    for (var obs in obstacles) {
      final obsComponent = RectangleComponent(size: Vector2(40, 40), position: obs, paint: Paint()..color = Colors.red, anchor: Anchor.center);
      add(obsComponent);
      obstacleComponents.add(obsComponent);
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    
    for (int i = 0; i < obstacles.length; i++) {
      obstacles[i].y += 80 * dt;
      if (obstacles[i].y > 800) obstacles[i].y = -50;
      if ((obstacles[i] - playerPos).length < 40) {
        completed = true;
        onFailure();
        return;
      }
      // Update obstacle positions
      obstacleComponents[i].position = obstacles[i];
    }
    
    if (timeLeft <= 0) {
      completed = true;
      onSuccess();
    }
    
    // Update player position
    player.position = playerPos;
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    playerPos = event.localPosition.clone();
  }
}

// GAME 14: REACTION TIME - Click when color changes
class ReactionTimeGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  bool isGreen = false;
  double changeTimer = 2.0;
  late RectangleComponent colorBox;

  ReactionTimeGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    add(TextComponent(
      text: 'CLICK WHEN GREEN!',
      position: Vector2(200, 100),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    // Create color box once
    colorBox = RectangleComponent(
      size: Vector2(140, 140),
      position: Vector2(200, 400),
      paint: Paint()..color = Colors.red,
      anchor: Anchor.center,
    );
    add(colorBox);
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    changeTimer -= dt;
    
    if (changeTimer <= 0 && !isGreen) {
      isGreen = true;
    }
    
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    
    // Update color instead of recreating
    colorBox.paint.color = isGreen ? Colors.green : Colors.red;
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    if (isGreen && (Vector2(200, 400) - event.localPosition).length < 70) {
      completed = true;
      onSuccess();
    } else if (!isGreen) {
      completed = true;
      onFailure();
    }
  }
}

// GAME 15: SORT COLORS - Drag items to correct zones
class SortColorsGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 6.0;
  bool completed = false;
  List<Map<String, dynamic>> items = [];
  int sorted = 0;
  List<CircleComponent> itemComponents = [];

  SortColorsGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    items = [
      {'pos': Vector2(150, 200), 'color': Colors.red, 'sorted': false},
      {'pos': Vector2(250, 200), 'color': Colors.blue, 'sorted': false},
      {'pos': Vector2(200, 350), 'color': Colors.red, 'sorted': false},
    ];
    
    add(TextComponent(
      text: 'TAP RED CIRCLES!',
      position: Vector2(200, 100),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    // Create item components once
    for (var item in items) {
      final circle = CircleComponent(
        radius: 40,
        position: item['pos'],
        paint: Paint()..color = item['color'],
        anchor: Anchor.center,
      );
      add(circle);
      itemComponents.add(circle);
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    
    // Update visibility based on sorted status
    for (int i = 0; i < items.length; i++) {
      itemComponents[i].paint.color = items[i]['color'];
      if (items[i]['sorted']) {
        itemComponents[i].removeFromParent();
      }
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    for (var item in items) {
      if (!item['sorted'] && ((item['pos'] as Vector2) - event.localPosition).length < 40) {
        if (item['color'] == Colors.red) {
          item['sorted'] = true;
          sorted++;
          if (sorted >= 2) {
            completed = true;
            onSuccess();
          }
        } else {
          completed = true;
          onFailure();
        }
        break;
      }
    }
  }
}

// GAME 16: SWIPE DIRECTION - Swipe in the shown direction
class SwipeDirectionGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  String direction = 'RIGHT';
  Vector2? tapStart;

  SwipeDirectionGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    List<String> dirs = ['RIGHT', 'LEFT', 'UP', 'DOWN'];
    direction = dirs[Random().nextInt(dirs.length)];
    
    add(TextComponent(
      text: 'SWIPE $direction!',
      position: Vector2(200, 200),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 32, fontWeight: FontWeight.bold)),
    ));
    
    String arrow = '→';
    if (direction == 'LEFT') arrow = '←';
    if (direction == 'UP') arrow = '↑';
    if (direction == 'DOWN') arrow = '↓';
    
    add(TextComponent(
      text: arrow,
      position: Vector2(200, 400),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 80)),
    ));
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    tapStart = event.localPosition.clone();
  }
  
  @override
  void onTapUp(TapUpEvent event) {
    if (completed || tapStart == null) return;
    
    Vector2 swipe = event.localPosition - tapStart!;
    if (swipe.length < 50) return;
    
    bool correct = false;
    if (direction == 'RIGHT' && swipe.x > 50 && swipe.x.abs() > swipe.y.abs()) correct = true;
    if (direction == 'LEFT' && swipe.x < -50 && swipe.x.abs() > swipe.y.abs()) correct = true;
    if (direction == 'UP' && swipe.y < -50 && swipe.y.abs() > swipe.x.abs()) correct = true;
    if (direction == 'DOWN' && swipe.y > 50 && swipe.y.abs() > swipe.x.abs()) correct = true;
    
    completed = true;
    if (correct) {
      onSuccess();
    } else {
      onFailure();
    }
  }
}

// GAME 17: GUESS HIGHER/LOWER - Guess if next number is higher or lower
class GuessHigherLowerGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  int currentNum = 0;
  int nextNum = 0;

  GuessHigherLowerGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    currentNum = Random().nextInt(10) + 1;
    nextNum = Random().nextInt(10) + 1;
    
    add(TextComponent(
      text: 'HIGHER OR LOWER?',
      position: Vector2(200, 80),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    add(TextComponent(
      text: '$currentNum',
      position: Vector2(200, 180),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 56, fontWeight: FontWeight.bold)),
    ));
    
    add(RectangleComponent(
      size: Vector2(120, 60),
      position: Vector2(120, 350),
      paint: Paint()..color = Colors.green,
      anchor: Anchor.center,
    ));
    add(TextComponent(
      text: 'HIGHER',
      position: Vector2(120, 350),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 16, fontWeight: FontWeight.bold)),
    ));
    
    add(RectangleComponent(
      size: Vector2(120, 60),
      position: Vector2(280, 350),
      paint: Paint()..color = Colors.red,
      anchor: Anchor.center,
    ));
    add(TextComponent(
      text: 'LOWER',
      position: Vector2(280, 350),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 16, fontWeight: FontWeight.bold)),
    ));
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    
    if ((Vector2(120, 350) - event.localPosition).length < 60) {
      completed = true;
      if (nextNum > currentNum) {
        onSuccess();
      } else {
        onFailure();
      }
    } else if ((Vector2(280, 350) - event.localPosition).length < 60) {
      completed = true;
      if (nextNum < currentNum) {
        onSuccess();
      } else {
        onFailure();
      }
    }
  }
}

// GAME 18: CONNECT DOTS - Draw through all dots in order
class ConnectDotsGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 6.0;
  bool completed = false;
  List<Vector2> dots = [];
  int currentDot = 0;
  bool touching = false;
  List<CircleComponent> dotComponents = [];
  List<TextComponent> dotLabels = [];

  ConnectDotsGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    dots = [
      Vector2(100, 200),
      Vector2(200, 150),
      Vector2(300, 200),
      Vector2(250, 350),
      Vector2(150, 350),
    ];
    
    add(TextComponent(
      text: 'CONNECT ALL DOTS!',
      position: Vector2(200, 80),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    // Create dot components once
    for (int i = 0; i < dots.length; i++) {
      final circle = CircleComponent(
        radius: 20,
        position: dots[i],
        paint: Paint()..color = Colors.grey,
        anchor: Anchor.center,
      );
      add(circle);
      dotComponents.add(circle);
      
      final label = TextComponent(
        text: '${i + 1}',
        position: dots[i],
        anchor: Anchor.center,
        textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 16, fontWeight: FontWeight.bold)),
      );
      add(label);
      dotLabels.add(label);
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    
    // Update dot colors instead of recreating
    for (int i = 0; i < dots.length; i++) {
      dotComponents[i].paint.color = i < currentDot ? Colors.green : (i == currentDot ? Colors.yellow : Colors.grey);
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    if ((dots[currentDot] - event.localPosition).length < 30) {
      touching = true;
      currentDot++;
      if (currentDot >= dots.length) {
        completed = true;
        onSuccess();
      }
    }
  }
}

// GAME 19: STOP TIMER - Stop timer at exact second
class StopTimerGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 8.0;
  bool completed = false;
  double timer = 0;
  double targetTime = 3.0;
  late TextComponent timerDisplay;

  StopTimerGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    add(TextComponent(
      text: 'STOP AT 3.0 SECONDS!',
      position: Vector2(200, 80),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 22, fontWeight: FontWeight.bold)),
    ));
    
    add(RectangleComponent(
      size: Vector2(160, 60),
      position: Vector2(200, 400),
      paint: Paint()..color = Colors.red,
      anchor: Anchor.center,
    ));
    add(TextComponent(
      text: 'STOP!',
      position: Vector2(200, 400),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 28, fontWeight: FontWeight.bold)),
    ));
    
    // Create timer display once
    timerDisplay = TextComponent(
      text: '0.00s',
      position: Vector2(200, 250),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 48)),
    );
    add(timerDisplay);
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    timer += dt;
    
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    
    // Update timer text instead of recreating
    timerDisplay.text = '${timer.toStringAsFixed(2)}s';
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    if ((Vector2(200, 400) - event.localPosition).length < 80) {
      completed = true;
      double diff = (timer - targetTime).abs();
      if (diff < 0.3) {
        onSuccess();
      } else {
        onFailure();
      }
    }
  }
}

// GAME 20: COUNT OBJECTS - Count and select correct number
class CountObjectsGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  int correctCount = 0;
  List<int> options = [];
  List<Vector2> objectPositions = [];
  List<Vector2> buttonPositions = [Vector2(120, 650), Vector2(200, 650), Vector2(280, 650)];

  CountObjectsGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    correctCount = Random().nextInt(5) + 3;
    
    for (int i = 0; i < correctCount; i++) {
      objectPositions.add(Vector2(
        100.0 + Random().nextDouble() * 200,
        150.0 + Random().nextDouble() * 200,
      ));
    }
    
    options = [correctCount, correctCount + 1, correctCount - 1];
    options.shuffle();
    
    add(TextComponent(
      text: 'HOW MANY STARS?',
      position: Vector2(200, 80),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    for (var pos in objectPositions) {
      add(TextComponent(
        text: '⭐',
        position: pos,
        anchor: Anchor.center,
        textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 28)),
      ));
    }
    
    for (int i = 0; i < options.length; i++) {
      add(RectangleComponent(
        size: Vector2(80, 50),
        position: buttonPositions[i],
        paint: Paint()..color = Colors.blue,
        anchor: Anchor.center,
      ));
      add(TextComponent(
        text: '${options[i]}',
        position: buttonPositions[i],
        anchor: Anchor.center,
        textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 28, fontWeight: FontWeight.bold)),
      ));
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    for (int i = 0; i < buttonPositions.length; i++) {
      if ((buttonPositions[i] - event.localPosition).length < 50) {
        completed = true;
        if (options[i] == correctCount) {
          onSuccess();
        } else {
          onFailure();
        }
        break;
      }
    }
  }
}

// GAME 4: MATCH COLORS - Tap the matching colored button
class MatchColorsGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  Color targetColor = Colors.red;
  List<Color> colors = [Colors.red, Colors.blue, Colors.green, Colors.yellow];
  late List<Vector2> positions;

  MatchColorsGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    colors.shuffle();
    targetColor = colors[Random().nextInt(colors.length)];
    positions = [Vector2(120, 250), Vector2(280, 250), Vector2(120, 450), Vector2(280, 450)];
    
    add(TextComponent(
      text: 'TAP ${_colorName(targetColor).toUpperCase()}!',
      position: Vector2(200, 100),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: TextStyle(color: targetColor, fontSize: 28, fontWeight: FontWeight.bold)),
    ));
    
    for (int i = 0; i < colors.length; i++) {
      add(CircleComponent(radius: 40, position: positions[i], paint: Paint()..color = colors[i], anchor: Anchor.center));
    }
  }
  
  String _colorName(Color c) {
    if (c == Colors.red) return 'red';
    if (c == Colors.blue) return 'blue';
    if (c == Colors.green) return 'green';
    return 'yellow';
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    for (int i = 0; i < positions.length; i++) {
      if ((positions[i] - event.localPosition).length < 50) {
        if (colors[i] == targetColor) {
          completed = true;
          onSuccess();
        } else {
          completed = true;
          onFailure();
        }
        break;
      }
    }
  }
}

// GAME 5: SEQUENCE MEMORY - Remember and repeat pattern
class SequenceMemoryGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 8.0;
  bool completed = false;
  List<int> sequence = [];
  List<int> userSequence = [];
  bool showing = true;
  double showTimer = 0;
  int showIndex = 0;
  List<Vector2> positions = [Vector2(130, 250), Vector2(270, 250), Vector2(130, 450), Vector2(270, 450)];
  late TextComponent instructionText;
  List<CircleComponent> circles = [];

  SequenceMemoryGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    for (int i = 0; i < 3; i++) {
      sequence.add(Random().nextInt(4));
    }
    instructionText = TextComponent(
      text: 'REMEMBER!',
      position: Vector2(200, 100),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 28, fontWeight: FontWeight.bold)),
    );
    add(instructionText);
    
    // Create circles once
    for (int i = 0; i < 4; i++) {
      final circle = CircleComponent(radius: 40, position: positions[i], paint: Paint()..color = Colors.grey, anchor: Anchor.center);
      add(circle);
      circles.add(circle);
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    
    if (showing) {
      showTimer += dt;
      if (showTimer > 0.8) {
        showTimer = 0;
        showIndex++;
        if (showIndex > sequence.length) {
          showing = false;
          instructionText.text = 'REPEAT!';
        }
      }
      
      // Update circle colors instead of recreating
      for (int i = 0; i < 4; i++) {
        Color col = Colors.grey;
        if (showing && showIndex < sequence.length && sequence[showIndex] == i) {
          col = Colors.yellow;
        }
        circles[i].paint.color = col;
      }
    }
    
    if (!showing && timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed || showing) return;
    for (int i = 0; i < positions.length; i++) {
      if ((positions[i] - event.localPosition).length < 40) {
        userSequence.add(i);
        if (userSequence.length <= sequence.length) {
          if (userSequence[userSequence.length - 1] != sequence[userSequence.length - 1]) {
            completed = true;
            onFailure();
            return;
          }
          if (userSequence.length == sequence.length) {
            completed = true;
            onSuccess();
            return;
          }
        }
        break;
      }
    }
  }
}

// GAME 6: POP BUBBLES - Pop 5 bubbles
class PopBubblesGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  List<Vector2> bubbles = [];
  List<CircleComponent> bubbleComponents = [];
  int popped = 0;

  PopBubblesGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    for (int i = 0; i < 5; i++) {
      bubbles.add(Vector2(80.0 + i * 65, 300));
    }
    add(TextComponent(
      text: 'POP ALL BUBBLES!',
      position: Vector2(200, 100),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    // Create bubble components once
    for (var bubble in bubbles) {
      final circle = CircleComponent(radius: 30, position: bubble, paint: Paint()..color = Colors.blue.withOpacity(0.5), anchor: Anchor.center);
      add(circle);
      bubbleComponents.add(circle);
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    for (int i = bubbles.length - 1; i >= 0; i--) {
      if ((bubbles[i] - event.localPosition).length < 30) {
        bubbles.removeAt(i);
        bubbleComponents[i].removeFromParent();
        bubbleComponents.removeAt(i);
        popped++;
        if (popped >= 5) {
          completed = true;
          onSuccess();
        }
        break;
      }
    }
  }
}

// GAME 7: DRAW LINE - Connect start to end
class DrawLineGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  Vector2 start = Vector2(100, 300);
  Vector2 end = Vector2(300, 300);
  bool drawing = false;
  Vector2? currentPos;
  
  DrawLineGame({required this.onSuccess, required this.onFailure});
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    final dims = GameDimensions(game.size);

    add(TextComponent(
      text: 'CONNECT THE DOTS!',
      position: dims.percent(0.5, 0.13),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    add(CircleComponent(radius: 16, position: start, paint: Paint()..color = Colors.green, anchor: Anchor.center));
    add(CircleComponent(radius: 16, position: end, paint: Paint()..color = Colors.red, anchor: Anchor.center));
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    
    if (drawing && currentPos != null) {
      if ((currentPos! - end).length < 30) {
        completed = true;
        onSuccess();
      }
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if ((event.localPosition - start).length < 30) {
      drawing = true;
      currentPos = event.localPosition.clone();
    }
  }
}

// GAME 8: FIND ODD ONE - Find the different item
class FindOddOneGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  int oddIndex = 0;
  List<Vector2> positions = [];

  FindOddOneGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    oddIndex = Random().nextInt(6);
    for (int i = 0; i < 6; i++) {
      positions.add(Vector2(100.0 + (i % 2) * 120, 200.0 + (i ~/ 2) * 120));
    }
    
    add(TextComponent(
      text: 'FIND THE ODD ONE!',
      position: Vector2(200, 80),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    for (int i = 0; i < positions.length; i++) {
      if (i == oddIndex) {
        add(RectangleComponent(size: Vector2(50, 50), position: positions[i], paint: Paint()..color = Colors.red, anchor: Anchor.center));
      } else {
        add(CircleComponent(radius: 25, position: positions[i], paint: Paint()..color = Colors.blue, anchor: Anchor.center));
      }
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    for (int i = 0; i < positions.length; i++) {
      if ((positions[i] - event.localPosition).length < 40) {
        if (i == oddIndex) {
          completed = true;
          onSuccess();
        } else {
          completed = true;
          onFailure();
        }
        break;
      }
    }
  }
}

// GAME 9: TIMING CLICK - Click when bar reaches target
class TimingClickGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  double barProgress = 0;
  double barSpeed = 0.5;
  late RectangleComponent background;
  late RectangleComponent greenZone;
  late RectangleComponent indicator;

  TimingClickGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    add(TextComponent(
      text: 'CLICK WHEN GREEN!',
      position: Vector2(200, 100),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 24, fontWeight: FontWeight.bold)),
    ));
    
    // Create bar components once
    background = RectangleComponent(size: Vector2(300, 30), position: Vector2(50, 300), paint: Paint()..color = Colors.grey, anchor: Anchor.topLeft);
    add(background);
    
    greenZone = RectangleComponent(size: Vector2(60, 30), position: Vector2(80, 300), paint: Paint()..color = Colors.green, anchor: Anchor.topLeft);
    add(greenZone);
    
    indicator = RectangleComponent(size: Vector2(8, 40), position: Vector2(50, 295), paint: Paint()..color = Colors.red, anchor: Anchor.topLeft);
    add(indicator);
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    barProgress += barSpeed * dt;
    if (barProgress > 1) barProgress = 0;
    
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    
    // Update indicator position instead of recreating
    indicator.position = Vector2(50 + barProgress * 300, 295);
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    if (barProgress > 0.15 && barProgress < 0.35) {
      completed = true;
      onSuccess();
    } else {
      completed = true;
      onFailure();
    }
  }
}

// GAME 10: MATH QUIZ - Solve simple math problem
class MathQuizGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  int num1 = 0, num2 = 0, answer = 0;
  List<int> options = [];
  List<Vector2> positions = [Vector2(120, 450), Vector2(280, 450), Vector2(120, 550), Vector2(280, 550)];

  MathQuizGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    num1 = Random().nextInt(10) + 1;
    num2 = Random().nextInt(10) + 1;
    answer = num1 + num2;
    
    options = [answer, answer + 1, answer - 1, answer + 2];
    options.shuffle();
    
    add(TextComponent(
      text: '$num1 + $num2 = ?',
      position: Vector2(200, 150),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 36, fontWeight: FontWeight.bold)),
    ));
    
    for (int i = 0; i < options.length; i++) {
      add(RectangleComponent(size: Vector2(80, 60), position: positions[i], paint: Paint()..color = Colors.blue, anchor: Anchor.center));
      add(TextComponent(
        text: '${options[i]}',
        position: positions[i],
        anchor: Anchor.center,
        textRenderer: TextPaint(style: const TextStyle(color: Colors.white, fontSize: 28)),
      ));
    }
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    for (int i = 0; i < positions.length; i++) {
      if ((positions[i] - event.localPosition).length < 50) {
        if (options[i] == answer) {
          completed = true;
          onSuccess();
        } else {
          completed = true;
          onFailure();
        }
        break;
      }
    }
  }
}

// GAME 11: SHOOT TARGET - Tap moving target
class ShootTargetGame extends PositionComponent with TapCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  Vector2 targetPos = Vector2(200, 300);
  Vector2 targetVel = Vector2(80, 60);
  late CircleComponent target;

  ShootTargetGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    add(TextComponent(
      text: 'HIT THE TARGET!',
      position: Vector2(200, 80),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 28, fontWeight: FontWeight.bold)),
    ));
    
    // Create target once
    target = CircleComponent(radius: 25, position: targetPos, paint: Paint()..color = Colors.red, anchor: Anchor.center);
    add(target);
  }
  
  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;
    
    targetPos += targetVel * dt;
    if (targetPos.x < 40 || targetPos.x > 360) targetVel.x *= -1;
    if (targetPos.y < 150 || targetPos.y > 750) targetVel.y *= -1;
    
    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }
    
    // Update target position instead of recreating
    target.position = targetPos;
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (completed) return;
    if ((targetPos - event.localPosition).length < 30) {
      completed = true;
      onSuccess();
    }
  }
}

// GAME 12: CATCH CORRECT - Catch only the correct falling objects
class CatchCorrectGame extends PositionComponent with TapCallbacks, DragCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 6.0;
  bool completed = false;
  List<Map<String, dynamic>> objects = [];
  late Vector2 basketPos;
  int caught = 0;
  String targetShape = 'circle';
  List<PositionComponent> objectComponents = [];
  late RectangleComponent basket;

  CatchCorrectGame({required this.onSuccess, required this.onFailure});
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    final dims = GameDimensions(game.size);
    basketPos = dims.percent(0.5, 0.85);
    targetShape = Random().nextBool() ? 'circle' : 'square';

    for (int i = 0; i < 5; i++) {
      objects.add({
        'pos': Vector2(dims.width * (0.15 + Random().nextDouble() * 0.7), -50.0 - i * 100),
        'shape': Random().nextBool() ? 'circle' : 'square',
      });
    }

    add(TextComponent(
      text: 'CATCH ${targetShape.toUpperCase()}S ONLY!',
      position: dims.percent(0.5, 0.05),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 22, fontWeight: FontWeight.bold)),
    ));

    // Create object components once
    for (var obj in objects) {
      PositionComponent component;
      if (obj['shape'] == 'circle') {
        component = CircleComponent(radius: 16, position: obj['pos'], paint: Paint()..color = Colors.blue, anchor: Anchor.center);
      } else {
        component = RectangleComponent(size: Vector2(32, 32), position: obj['pos'], paint: Paint()..color = Colors.green, anchor: Anchor.center);
      }
      add(component);
      objectComponents.add(component);
    }

    // Create basket once
    basket = RectangleComponent(size: Vector2(60, 15), position: basketPos, paint: Paint()..color = Colors.orange, anchor: Anchor.center);
    add(basket);
  }

  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    final dims = GameDimensions(game.size);
    timeLeft -= dt;

    for (int i = 0; i < objects.length; i++) {
      objects[i]['pos'].y += 120 * dt;
      if (((objects[i]['pos'] as Vector2) - basketPos).length < 40 && objects[i]['shape'] == targetShape) {
        objects[i]['pos'].y = -100;
        caught++;
        if (caught >= 3) {
          completed = true;
          onSuccess();
          return;
        }
      }
      if (objects[i]['pos'].y > dims.height) {
        objects[i]['pos'] = Vector2(dims.width * (0.15 + Random().nextDouble() * 0.7), -50);
      }

      // Update component positions
      objectComponents[i].position = objects[i]['pos'];
    }

    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }

    // Update basket position
    basket.position = basketPos;
  }

  @override
  void onTapDown(TapDownEvent event) {
    final dims = GameDimensions(game.size);
    basketPos.x = dims.clampX(event.localPosition.x);
  }

  @override
  void onDragUpdate(DragUpdateEvent event) {
    final dims = GameDimensions(game.size);
    basketPos.x = dims.clampX(event.localEndPosition.x);
  }
}

// GAME 13: BALANCE - Keep the bar balanced
class BalanceGame extends PositionComponent with TapCallbacks, DragCallbacks, HasGameReference<MicroGameQuiz> {
  final VoidCallback onSuccess;
  final VoidCallback onFailure;
  double timeLeft = 5.0;
  bool completed = false;
  double angle = 0;
  double targetAngle = 0;
  double successTime = 0;
  late RectangleComponent balanceBar;
  late Vector2 centerPos;

  BalanceGame({required this.onSuccess, required this.onFailure});

  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    position = Vector2.zero();

    // Use dynamic positioning
    centerPos = Vector2(game.size.x / 2, game.size.y * 0.4);

    add(TextComponent(
      text: 'KEEP BALANCED!',
      position: Vector2(game.size.x / 2, game.size.y * 0.15),
      anchor: Anchor.center,
      textRenderer: TextPaint(style: const TextStyle(color: Colors.yellow, fontSize: 28, fontWeight: FontWeight.bold)),
    ));

    // Create balance bar once
    balanceBar = RectangleComponent(
      size: Vector2(160, 16),
      position: centerPos,
      paint: Paint()..color = Colors.blue,
      anchor: Anchor.center,
    );
    add(balanceBar);
  }

  @override
  void update(double dt) {
    super.update(dt);
    if (completed) return;
    timeLeft -= dt;

    angle += (targetAngle - angle) * 2 * dt;

    if (angle.abs() < 0.1) {
      successTime += dt;
      if (successTime > 2.5) {
        completed = true;
        onSuccess();
      }
    } else {
      successTime = 0;
    }

    if (timeLeft <= 0) {
      completed = true;
      onFailure();
    }

    // Update angle instead of recreating
    balanceBar.angle = angle;
  }

  @override
  void onTapDown(TapDownEvent event) {
    targetAngle = (event.localPosition.x - centerPos.x) / 160;
  }

  @override
  void onDragUpdate(DragUpdateEvent event) {
    targetAngle = (event.localEndPosition.x - centerPos.x) / 160;
  }
}
class GarageScreen extends PositionComponent with HasGameReference<MicroGameQuiz> {
  final PlayerData playerData;
  final VoidCallback onBack;

  GarageScreen({
    required this.playerData,
    required this.onBack,
  });
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    final dims = GameDimensions(game.size);

    add(TextComponent(
      text: 'GARAGE',
      position: dims.percent(0.5, 0.05),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.yellow,
          fontSize: 32,
          fontWeight: FontWeight.bold,
        ),
      ),
    ));

    add(TextComponent(
      text: 'Selected: ${playerData.selectedCharacter}',
      position: dims.percent(0.5, 0.11),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 16,
        ),
      ),
    ));

    // Character selection
    double startX = dims.width * 0.19;
    double startY = dims.height * 0.2;
    int index = 0;

    for (var character in playerData.ownedCharacters) {
      add(CharacterButton(
        character: character,
        position: Vector2(startX + (index % 2) * dims.width * 0.32, startY + (index ~/ 2) * dims.height * 0.12),
        isSelected: character == playerData.selectedCharacter,
        onSelect: () {
          playerData.selectedCharacter = character;
          game.showGarage(); // Refresh
        },
      ));
      index++;
    }

    add(MenuButton(
      text: 'BACK',
      position: dims.percent(0.5, 0.9),
      size: Vector2(180, 50),
      color: Colors.grey,
      onPressed: onBack,
    ));
  }
}

// Character Button
class CharacterButton extends PositionComponent with TapCallbacks {
  final String character;
  final bool isSelected;
  final VoidCallback onSelect;
  
  CharacterButton({
    required this.character,
    required Vector2 position,
    required this.isSelected,
    required this.onSelect,
  }) : super(
    position: position,
    size: Vector2(150, 80),
    anchor: Anchor.center,
  );
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    
    add(RectangleComponent(
      size: size,
      paint: Paint()..color = isSelected ? Colors.green : Colors.blue.withOpacity(0.7),
      anchor: Anchor.center,
    ));
    
    add(TextComponent(
      text: character,
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 20,
          fontWeight: FontWeight.bold,
        ),
      ),
    ));
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    onSelect();
  }
}

// Shop Screen
class ShopScreen extends PositionComponent with HasGameReference<MicroGameQuiz> {
  final PlayerData playerData;
  final VoidCallback onBack;

  ShopScreen({
    required this.playerData,
    required this.onBack,
  });
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    size = game.size;
    final dims = GameDimensions(game.size);

    add(TextComponent(
      text: 'SHOP',
      position: dims.percent(0.5, 0.05),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.yellow,
          fontSize: 32,
          fontWeight: FontWeight.bold,
        ),
      ),
    ));

    add(TextComponent(
      text: 'Coins: ${playerData.coins}',
      position: dims.percent(0.5, 0.11),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.yellow,
          fontSize: 20,
        ),
      ),
    ));

    // Available characters
    double startX = dims.width * 0.19;
    double startY = dims.height * 0.2;
    int index = 0;

    for (var character in playerData.availableCharacters) {
      if (!playerData.ownedCharacters.contains(character)) {
        add(ShopItem(
          character: character,
          price: playerData.characterPrices[character] ?? 0,
          position: Vector2(startX + (index % 2) * dims.width * 0.32, startY + (index ~/ 2) * dims.height * 0.12),
          canBuy: playerData.canBuyCharacter(character),
          onBuy: () {
            playerData.buyCharacter(character);
            game.showShop(); // Refresh
          },
        ));
        index++;
      }
    }

    add(MenuButton(
      text: 'BACK',
      position: dims.percent(0.5, 0.9),
      size: Vector2(180, 50),
      color: Colors.grey,
      onPressed: onBack,
    ));
  }
}

// Shop Item
class ShopItem extends PositionComponent with TapCallbacks {
  final String character;
  final int price;
  final bool canBuy;
  final VoidCallback onBuy;
  
  ShopItem({
    required this.character,
    required this.price,
    required Vector2 position,
    required this.canBuy,
    required this.onBuy,
  }) : super(
    position: position,
    size: Vector2(150, 80),
    anchor: Anchor.center,
  );
  
  @override
  Future<void> onLoad() async {
    await super.onLoad();
    
    add(RectangleComponent(
      size: size,
      paint: Paint()..color = canBuy ? Colors.purple : Colors.grey,
      anchor: Anchor.center,
    ));
    
    add(TextComponent(
      text: character,
      position: Vector2(0, -15),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.white,
          fontSize: 18,
          fontWeight: FontWeight.bold,
        ),
      ),
    ));
    
    add(TextComponent(
      text: '$price coins',
      position: Vector2(0, 10),
      anchor: Anchor.center,
      textRenderer: TextPaint(
        style: const TextStyle(
          color: Colors.yellow,
          fontSize: 16,
        ),
      ),
    ));
  }
  
  @override
  void onTapDown(TapDownEvent event) {
    if (canBuy) {
      onBuy();
    }
  }
}

// Flutter wrapper
void main() {
  runApp(GameWidget(game: MicroGameQuiz()));
}
