using Raylib_cs;

const string dayNightTitle = "Day & Night";
Raylib.InitWindow(800, 480, dayNightTitle);
const int size = 16;

bool[,] board = new bool[50, 30];

var whiteBall = new Ball
    { X = (400 - size) / 2.0f, Y = (480 - size) / 2.0f, VelocityX = 3, VelocityY = 3, Color = Color.White };
var blackBall = new Ball
    { X = 400 + (400 - size) / 2.0f, Y = (480 - size) / 2.0f, VelocityX = 3, VelocityY = 3, Color = Color.Black };

InitBoard(board, out var days, out var nights);

Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    MoveBall(whiteBall);
    MoveBall(blackBall);
    CheckBoard(board, true, blackBall, ref days, ref nights);
    CheckBoard(board, false, whiteBall, ref nights, ref days);
    Raylib.BeginDrawing();
    DrawBoard(board);
    Raylib.DrawText($"Days: {days}", 150, 400, 20, Color.DarkGray);
    Raylib.DrawText($"Nights: {nights}", 550, 400, 20, Color.White);
    Raylib.DrawRectangle((int)whiteBall.X, (int)whiteBall.Y, size, size, Color.Black);
    Raylib.DrawRectangle((int)blackBall.X, (int)blackBall.Y, size, size, Color.RayWhite);
    Raylib.EndDrawing();
}

Raylib.CloseWindow();

void MoveBall(Ball ball)
{
    ball.X = Math.Clamp(ball.X + ball.VelocityX, 0, 800 - size);
    ball.Y = Math.Clamp(ball.Y + ball.VelocityY, 0, 480 - size);
    if (ball.X <= 0 || ball.X >= 800 - size)
    {
        ball.VelocityX = -ball.VelocityX;
    }

    if (ball.Y <= 0 || ball.Y >= 480 - size)
    {
        ball.VelocityY = -ball.VelocityY;
    }
}

void CheckBoard(bool[,] boardStates, bool state, Ball ball, ref int incState, ref int decState)
{
    if (boardStates[ball.BoardX, ball.BoardY] != state) return;
    boardStates[ball.BoardX, ball.BoardY] = !state;
    var next = Random.Shared.Next();
    if (next % 2 >= 0)
        ball.VelocityY = -ball.VelocityY;
    if (next % 2 == 0)
        ball.VelocityX = -ball.VelocityX;
    incState--;
    decState++;
}

void InitBoard(bool[,] bools, out int daysStart, out int nightsStart)
{
    daysStart = 25 * 30;
    nightsStart = 25 * 30;
    for (int i = 0; i < 25; i++)
    {
        for (int j = 0; j < 30; j++)
        {
            bools[i, j] = true;
            bools[i + 25, j] = false;
        }
    }
}

void DrawBoard(bool[,] board1)
{
    for (var x = 0; x < 50; x++)
    {
        for (var y = 0; y < 30; y++)
        {
            Raylib.DrawRectangle(x * size, y * size, size, size, board1[x, y] ? Color.RayWhite : Color.Black);
        }
    }
}

class Ball
{
    public float X  { get; set; }
    public float Y { get; set; }

    public int BoardX => Math.Clamp((int)Math.Floor(X / 16), 0, 49);
    public int BoardY => Math.Clamp((int)Math.Floor(Y / 16), 0, 29);
    public int VelocityX { get; set; }
    public int VelocityY { get; set; }
    public Color Color { get; init; }
}