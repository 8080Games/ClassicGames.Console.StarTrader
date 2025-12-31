using ClassicGames.Console;
using ClassicGames.Engine;
using ClassicGames.Games;

namespace ClassicGames.Console.StarTrader;

class Program
{
    static void Main(string[] args)
    {
        var runner = new StarTraderRunner();
        runner.Run();
    }
}

class StarTraderRunner : ConsoleGameRunner
{
    protected override GameEngine CreateGame()
    {
        return StarTraderGame.CreateGame();
    }
}
