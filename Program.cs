using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Dynamic;
using System.Security.Cryptography;
using System.Data;
using System.Diagnostics;
using System.Xml;
using System.IO;
using WMPLib;
using System.Runtime.InteropServices;

namespace jegyzet09_10
{
    class Position 
    {
        int x;
        int y;

        public int X
        {
            get { return x; }
            set { x = value; }
        }
        public int Y
        {
            get { return y; }
            set { y = value; }
        }
        static public Position Add(Position p_1, Position p_2) 
        {
            double posX = p_2.X + p_1.X;
            double posY = p_2.Y + p_1.Y;
            return new Position((int)posX, (int)posY);
        }
        static public double Distance(Position p_1, Position p_2)
        {
            double posX = p_2.X - p_1.X;
            double posY = p_2.Y - p_1.Y;
            return Math.Sqrt(posX * posX + posY * posY);
        }
        public Position(int x, int y) 
        {
            this.x = x;
            this.y = y;
        }
    }
    class ConsoleSprite 
    {
        ConsoleColor backgroundColor;
        ConsoleColor foregroundColor;
        char glyph;

        public ConsoleColor BackgroundColor => backgroundColor;
        public ConsoleColor ForegroundColor => foregroundColor;
        public char Glyph => glyph;
        public ConsoleSprite(ConsoleColor backgroundColor, ConsoleColor foregroundColor, char glyph) 
        {
            this.backgroundColor = backgroundColor;
            this.foregroundColor = foregroundColor;
            this.glyph = glyph;
        }
    }
    class Player 
    {
        Position position;
        ConsoleSprite sprite;
        double fillingratio;
        int health;
        int ammo;
        bool alive;
        int combatpoints;
        int maxhealth;
        int maxammo;
        int bfgcells;
        int maxbfgcells;
        int sightrange;

        public Position Position 
        {
            get { return position; } 
            set { position = value; }
        }
        public ConsoleSprite Sprite => sprite;
        public double FillingRatio => fillingratio;
        public int Health { 
            get { return health; }
            set { if (value <= maxhealth && value >= 0) { health = value; } }
        }
        public int Ammo {
            get { return ammo; }
            set { if (value <= maxammo && value >= 0) { ammo = value; } }
        }
        public bool Alive => alive;
        public int CombatPoints => combatpoints;
        public int MaxHealth => maxhealth;
        public int Maxammo => maxammo;
        public int BFGCells => bfgcells;
        public int Sightrange => sightrange;

        public void Shoot() 
        {
            ammo--;
        }
        public void ShootBFG()
        {
            bfgcells--;
        }
        public void AddCombatPoints(int points)
        {
            combatpoints += points;
        }
        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0) { alive = false; }
        }
        public void PickUpAmmo(int ammoNum) 
        {
            ammo = ammo + ammoNum > maxammo ? maxammo : ammo + ammoNum;
        }
        public void PickUpHealth(int healthNum)
        {
            health = (health + healthNum > maxhealth) ? maxhealth : (health + healthNum);
        }
        public void PickUpBFGCell(int bfgcellNum)
        {
            bfgcells = (bfgcells + bfgcellNum > maxbfgcells) ? maxbfgcells : (bfgcells + bfgcellNum);
        }
        public Player(int x, int y) 
        {
            this.position = new Position(x, y);
            Console.SetCursorPosition(x, y);
            this.sprite = new ConsoleSprite(ConsoleColor.Black, ConsoleColor.Green, 'O');
            this.fillingratio = 0.4;
            this.combatpoints = 0;
            this.health = 100;
            this.maxhealth = 100 + (combatpoints / 10);
            this.ammo = 10;
            this.maxammo = 10 + (combatpoints / 50);
            this.bfgcells = 0;
            this.maxbfgcells = 3;
            this.sightrange = 8;
            this.alive = true;

        }
    }
    class Demon
    {
        public enum DemonType { Zombieman, Imp, Mancubus }
        public enum DemonStateType { Idle, Move, Attack }

        Position position;
        ConsoleSprite sprite;
        DemonType type;
        DemonStateType state;
        double fillingRatio;
        int health;
        bool alive;
        int sightRange;
        int attackRange;
        int speed;

        public Position Position
        {
            get { return position; }
            set { position = value; }
        }
        public ConsoleSprite Sprite => sprite;
        public DemonType Type => type;
        public DemonStateType State
        {
            get { return state; }
            set { state = value; }
        }
        public double FillingRatio => fillingRatio;
        public int Health
        {
            get { return health; }
            set { if (value >= 0) { health = value; } }
        }
        public bool Alive => alive;
        public int SightRange => sightRange;
        public int AttackRange => attackRange;
        public int Speed => speed;

        private void SetInitialProperities()
        {
            switch (type)
            {
                case DemonType.Zombieman:
                    fillingRatio = 0.4;
                    health = 20;
                    sightRange = 3;
                    attackRange = 1;
                    speed = 70;
                    sprite = new ConsoleSprite(ConsoleColor.Black, ConsoleColor.Yellow, 'o');
                    break;
                case DemonType.Imp:
                    fillingRatio = 0.4;
                    health = 60;
                    sightRange = 6;
                    attackRange = 3;
                    speed = 93;
                    sprite = new ConsoleSprite(ConsoleColor.Black, ConsoleColor.Red, 'o');
                    break;
                case DemonType.Mancubus:
                    fillingRatio = 0.96;
                    health = 600;
                    sightRange = 9;
                    attackRange = 6;
                    speed = 70;
                    sprite = new ConsoleSprite(ConsoleColor.Black, ConsoleColor.Red, 'D');
                    break;
                default:
                    break;
            }
        }
        public void UpdateState(Player player)
        {
            if (Position.Distance(player.Position, position) < attackRange)
            {
                state = DemonStateType.Attack;
            }
            else if (Position.Distance(player.Position, position) < sightRange)
            {
                state = DemonStateType.Move;
            }
            else
            {
                state = DemonStateType.Idle;
            }
        }
        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0) { alive = false; }
        }
        public Demon(int x, int y, DemonType type)
        {
            this.position = new Position(x, y);
            this.type = type;
            alive = true;
            this.state = DemonStateType.Idle;
            SetInitialProperities();
        }
    }
    class GameItem
    {
        public enum ItemType { Ammo, BFGCell, Door, LevelExit, Medkit, ToxicWaste, Wall }

        Position position;
        ConsoleSprite sprite;
        ItemType type;
        double fillingratio;
        bool avalible;

        public Position Position => position;
        public ConsoleSprite Sprite => sprite;
        public ItemType Type => type;
        public double FillingRatio => fillingratio;
        public bool Avalible => avalible;

        private void SetInitialProperities()
        {
            switch (type)
            {
                case ItemType.Ammo:
                    sprite = new ConsoleSprite(ConsoleColor.Red, ConsoleColor.White, 'A');
                    fillingratio = 0.0;
                    break;
                case ItemType.BFGCell:
                    sprite = new ConsoleSprite(ConsoleColor.Green, ConsoleColor.White, 'B');
                    fillingratio = 0.0;
                    break;
                case ItemType.Door:
                    sprite = new ConsoleSprite(ConsoleColor.DarkGray, ConsoleColor.White, '/');
                    fillingratio = 1.0;
                    break;
                case ItemType.LevelExit:
                    sprite = new ConsoleSprite(ConsoleColor.Blue, ConsoleColor.Black, 'E');
                    fillingratio = 1.0;
                    break;
                case ItemType.Medkit:
                    sprite = new ConsoleSprite(ConsoleColor.Gray, ConsoleColor.Black, '+');
                    fillingratio = 0.0;
                    break;
                case ItemType.ToxicWaste:
                    sprite = new ConsoleSprite(ConsoleColor.DarkGreen, ConsoleColor.Yellow, ':');
                    fillingratio = 0.0;
                    break;
                case ItemType.Wall:
                    sprite = new ConsoleSprite(ConsoleColor.DarkGray, ConsoleColor.White, ' ');
                    fillingratio = 1.0;
                    break;
                default:
                    break;
            }
        }
        public GameItem(int x, int y, ItemType type)
        {
            this.position = new Position(x, y);
            this.type = type;
            this.avalible = true;
            SetInitialProperities();
        }
        public void Interact()
        {
            if (type == ItemType.Ammo || type == ItemType.BFGCell || type == ItemType.Medkit)
            {
                avalible = false;
            }
            if (type == ItemType.Door)
            {
                if (fillingratio == 1.0)
                {
                    fillingratio = 0.0;
                    sprite = new ConsoleSprite(ConsoleColor.DarkGray, ConsoleColor.Red, '/');
                }
                else
                {
                    fillingratio = 1.0;
                    sprite = new ConsoleSprite(ConsoleColor.DarkGray, ConsoleColor.White, '/');
                }
            }
        }
    }
    class Game
    {
        public enum SoundEffectType { BFG, Door, ItemPickup, Pain, PlayerDeath, Shotgun }

        Player player;
        bool endRun;
        List<GameItem> gameItems;
        List<Demon> demons;
        ConsoleRenderer consoleRenderer;
        GameLogic gameLogic;
        Stopwatch stopwatchLogic = new Stopwatch();
        Stopwatch stopwatchRenderer = new Stopwatch();
        WindowsMediaPlayer musicplayer;
        WindowsMediaPlayer sfxplayer;

        public Player Player => player;
        public bool Exited
        {
            get { return endRun; }
            set { endRun = value; }
        }
        public List<GameItem> Items => gameItems;
        public List<Demon> Demons => demons;
        public WindowsMediaPlayer MusicPlayer => musicplayer;
        public WindowsMediaPlayer SfxPlayer => sfxplayer;

        public void PlaySoundEffect(SoundEffectType type) 
        {
            switch (type)
            {
                case SoundEffectType.BFG:
                    SfxPlayer.URL = "sounds/bfg.mp3";
                    break;
                case SoundEffectType.Door:
                    SfxPlayer.URL = "sounds/door.mp3";
                    break;
                case SoundEffectType.ItemPickup:
                    SfxPlayer.URL = "sounds/item_pickup.mp3";
                    break;
                case SoundEffectType.Pain:
                    SfxPlayer.URL = "sounds/pain.mp3";
                    break;
                case SoundEffectType.PlayerDeath:
                    SfxPlayer.URL = "sounds/player_death.mp3";
                    break;
                case SoundEffectType.Shotgun:
                    SfxPlayer.URL = "sounds/shotgun.mp3";
                    break;
                default:
                    break;
            }
            SfxPlayer.controls.play();
        }
        public void PlayMusic(string musicRoute) 
        {
            MusicPlayer.URL = musicRoute;
            MusicPlayer.controls.play();
        }
        public void LoadMapFromPlainText(string fileRoute) 
        {
            StreamReader file = new StreamReader(fileRoute);
            int lines = File.ReadAllLines(fileRoute).Count();
            int counter = 0;
            while (!file.EndOfStream)
            {
                string line = file.ReadLine();
                if (counter > 0)
                {
                    //MAP
                    for (int i = 0; i < line.Length; i++)
                    {
                        Demon demon;
                        switch (line[i])
                        {
                            case 'A':
                                GameItem ammo = new GameItem(counter - 1, i, GameItem.ItemType.Ammo);
                                gameItems.Add(ammo);
                                break;
                            case 'B':
                                GameItem bfgcell = new GameItem(counter - 1, i, GameItem.ItemType.BFGCell);
                                gameItems.Add(bfgcell);
                                break;
                            case 'D':
                                GameItem door = new GameItem(counter-1, i, GameItem.ItemType.Door);
                                gameItems.Add(door);
                                break;
                            case 'E':
                                GameItem exit = new GameItem(counter - 1, i, GameItem.ItemType.LevelExit);
                                gameItems.Add(exit);
                                break;
                            case 'M':
                                GameItem medkit = new GameItem(counter - 1, i, GameItem.ItemType.Medkit);
                                gameItems.Add(medkit);
                                break;
                            case 'T':
                                GameItem toxic = new GameItem(counter - 1, i, GameItem.ItemType.ToxicWaste);
                                gameItems.Add(toxic);
                                break;
                            case 'W':
                                GameItem wall = new GameItem(counter - 1, i, GameItem.ItemType.Wall);
                                gameItems.Add(wall);
                                break;
                            case 'z':
                                demon = new Demon(counter - 1, i, Demon.DemonType.Zombieman);
                                demons.Add(demon);
                                break;
                            case 'i':
                                demon = new Demon(counter - 1, i, Demon.DemonType.Imp);
                                demons.Add(demon);
                                break;
                            case 'm':
                                demon = new Demon(counter - 1, i, Demon.DemonType.Mancubus);
                                demons.Add(demon);
                                break;
                            case 'p':
                                player.Position = new Position(counter-1, i);
                                break;
                            default:
                                break;
                        }
                    }
                }
                else 
                {
                    //MAP size
                }
                counter++;
            }
        }
        private void UserAction()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey();
                switch (key.Key)
                {
                    case ConsoleKey.Escape:
                        Exited = true;
                        break;
                    case ConsoleKey.DownArrow:
                        gameLogic.Move(player, Position.Add(player.Position, new Position(0, 1)));
                        gameLogic.PlayerIndirectInteractionLogic();
                        break;
                    case ConsoleKey.UpArrow:
                        gameLogic.Move(player, Position.Add(player.Position, new Position(0, -1)));
                        gameLogic.PlayerIndirectInteractionLogic();
                        break;
                    case ConsoleKey.RightArrow:
                        gameLogic.Move(player, Position.Add(player.Position, new Position(1, 0)));
                        gameLogic.PlayerIndirectInteractionLogic();
                        break;
                    case ConsoleKey.LeftArrow:
                        gameLogic.Move(player, Position.Add(player.Position, new Position(-1, 0)));
                        gameLogic.PlayerIndirectInteractionLogic();
                        break;
                    case ConsoleKey.D:
                        gameLogic.PlayerDirectInteractionLogic();
                        break;
                    case ConsoleKey.A:
                        gameLogic.PlayerAttackLogic();
                        break;
                    case ConsoleKey.S:
                        gameLogic.PlayerBFGAttackLogic();
                        break;
                    default:
                        break;
                }
            }
        }
        public void Run()
        {
            stopwatchLogic.Start();
            stopwatchRenderer.Start();
            PlayMusic("sounds/doom_music.mp3");
            while (!Exited && player.Alive)
            {
                if (stopwatchLogic.ElapsedMilliseconds > 500) 
                {
                    gameLogic.UpdateGameState(1000);
                    stopwatchLogic.Restart();
                }
                if (stopwatchRenderer.ElapsedMilliseconds > 25)
                {
                    consoleRenderer.RenderGame();
                    stopwatchRenderer.Restart();
                }
                UserAction();
            }
            if (!player.Alive) { PlaySoundEffect(Game.SoundEffectType.PlayerDeath); }
            else { PlayMusic("sounds/level_complete.mp3"); }
            Console.ReadLine();
        }
        public Game()
        {
            Player player = new Player(0, 0);
            this.player = player;
            consoleRenderer = new ConsoleRenderer(this);
            gameLogic = new GameLogic(this);
            this.sfxplayer = new WindowsMediaPlayer();
            this.musicplayer = new WindowsMediaPlayer();

            gameItems = new List<GameItem>();
            demons = new List<Demon>();
        }
    }
    class ConsoleRenderer 
    {
        Game game;

        private void RenderHUD() 
        {
            Console.WindowHeight = 25;
            Console.WindowWidth = 50;
            Console.SetCursorPosition(0, Console.WindowHeight-5);
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            string playerData = $"HP: {game.Player.Health}\nAmmo: {game.Player.Ammo}\nBFGCells: {game.Player.BFGCells}";
            Console.Write(playerData);
        }
        private void RenderSingleSprite(Position position, ConsoleSprite sprite)
        {
            if (position.X < Console.WindowWidth && position.X >= 0 && position.Y < Console.WindowHeight && position.Y >= 0)
            {
                Console.SetCursorPosition((int)position.X, (int)position.Y);
                Console.BackgroundColor = sprite.BackgroundColor;
                Console.ForegroundColor = sprite.ForegroundColor;
                Console.Write(sprite.Glyph);
            }
        }
        public void RenderGame()
        {
            Console.CursorVisible = false;
            Console.ResetColor();
            Console.Clear();
            foreach (GameItem item in game.Items)
            {
                if (Position.Distance(item.Position, game.Player.Position) <= game.Player.Sightrange) 
                {
                    RenderSingleSprite(item.Position, item.Sprite);
                }
            }
            foreach (Demon demon in game.Demons)
            {
                if (Position.Distance(demon.Position, game.Player.Position) <= game.Player.Sightrange)
                {
                    RenderSingleSprite(demon.Position, demon.Sprite);
                }
            }
            RenderSingleSprite(game.Player.Position, game.Player.Sprite);
            RenderHUD();
        }
        public ConsoleRenderer(Game game) 
        {
            this.game = game;
        }
    }
    class GameLogic 
    {
        Random RNG = new Random();
        Game game;

        private List<Demon> GetDemonsWithinDistance(Position position, double distance)
        {
            List<Demon> selectedDemons = new List<Demon>();
            foreach (Demon demon in game.Demons)
            {
                if (Position.Distance(demon.Position, position) <= distance)
                {
                    selectedDemons.Add(demon);
                }
            }
            return selectedDemons;
        }
        private List<GameItem> GetGameItemsWithinDistance(Position position, double distance)
        {
            List<GameItem> selectedItems = new List<GameItem>();
            foreach (GameItem item in game.Items)
            {
                if (Position.Distance(item.Position, position) <= distance)
                {
                    selectedItems.Add(item);
                }
            }
            return selectedItems;
        }
        public void Move(Player player, Position destPosition)
        {
            if (GetTotalFillingRatio(destPosition) + player.FillingRatio <= 1.0)
            {
                player.Position = destPosition;
            }
        }
        public void Move(Demon demon, Position destPosition, long timePassed)
        {
            long movePossibility = (demon.Speed / 100) * (timePassed / 1000);
            if (movePossibility > RNG.NextDouble()) {
                if (GetTotalFillingRatio(destPosition) + demon.FillingRatio <= 1.0)
                {
                    demon.Position = destPosition;
                }
            }
        }
        public void PlayerAttackLogic()
        {
            if (game.Player.Ammo > 0)
            {
                game.Player.Shoot();
                game.PlaySoundEffect(Game.SoundEffectType.Shotgun);
                List<Demon> nearbyDemons = GetDemonsWithinDistance(game.Player.Position, game.Player.Sightrange);
                foreach (Demon demon in nearbyDemons)
                {
                    int damage = (2 * RNG.Next(35, 105)) / (int)(1 + Position.Distance(game.Player.Position, demon.Position));
                    demon.TakeDamage(damage);
                    if (!demon.Alive)
                    {
                        switch (demon.Type)
                        {
                            case Demon.DemonType.Zombieman:
                                game.Player.AddCombatPoints(1);
                                break;
                            case Demon.DemonType.Imp:
                                game.Player.AddCombatPoints(3);
                                break;
                            case Demon.DemonType.Mancubus:
                                game.Player.AddCombatPoints(10);
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
        }
        public void PlayerBFGAttackLogic() 
        {
            if (game.Player.BFGCells > 0)
            {
                game.Player.ShootBFG();
                game.PlaySoundEffect(Game.SoundEffectType.BFG);
                List<Demon> nearbyDemons = GetDemonsWithinDistance(game.Player.Position, game.Player.Sightrange);
                foreach (Demon demon in nearbyDemons)
                {
                    int damage = (2 * RNG.Next(100, 800)) / (int)(1 + Position.Distance(game.Player.Position, demon.Position));
                    demon.TakeDamage(damage);
                    if (!demon.Alive)
                    {
                        game.Player.AddCombatPoints(1);
                    }
                }
            }
        }
        private void DemonAttackLogic(Demon demon, long timePassed)
        {
            int damage = 1;
            switch (demon.Type)
            {
                case Demon.DemonType.Zombieman:
                    damage = (2 * RNG.Next(3, 16) * (int)(timePassed / 1000)) / (int)(1 + Position.Distance(game.Player.Position, demon.Position));
                    break;
                case Demon.DemonType.Imp:
                    damage = (2 * RNG.Next(3, 25) * (int)(timePassed / 1000)) / (int)(1 + Position.Distance(game.Player.Position, demon.Position));
                    break;
                case Demon.DemonType.Mancubus:
                    damage = (2 * RNG.Next(8, 65) * (int)(timePassed / 1000)) / (int)(1 + Position.Distance(game.Player.Position, demon.Position));
                    break;
                default:
                    break;
            }
            game.Player.TakeDamage(damage);
            game.PlaySoundEffect(Game.SoundEffectType.Pain);
        }
        private void DemonMoveLogic(Demon demon, long timePassed)
        {
            int x = demon.Position.X + RNG.Next(-1, 2);
            int y = demon.Position.Y + RNG.Next(-1, 2);
            Position targetPos = new Position(x, y);
            Move(demon, targetPos, timePassed);
        }
        private void UpdateDemons(long timePassed)
        {
            foreach (Demon demon in game.Demons)
            {
                demon.UpdateState(game.Player);
                switch (demon.State)
                {
                    case Demon.DemonStateType.Idle:
                        break;
                    case Demon.DemonStateType.Move:
                        DemonMoveLogic(demon, timePassed);
                        break;
                    case Demon.DemonStateType.Attack:
                        DemonAttackLogic(demon, timePassed);
                        break;
                    default:
                        break;
                }
                DemonIndirectInteractionLogic(demon);
            }
        }
        private double GetTotalFillingRatio(Position position)
        {
            double totalFillingRatio = 0.0;
            List<GameItem> items = GetGameItemsWithinDistance(position, 0.0);
            List<Demon> demons = GetDemonsWithinDistance(position, 0.0);
            foreach (GameItem item in items)
            {
                totalFillingRatio += item.FillingRatio;
            }
            foreach (Demon demon in demons)
            {
                totalFillingRatio += demon.FillingRatio;
            }
            return totalFillingRatio;
        }
        private void CleanUpGameItems()
        {
            List<GameItem> filteredList = new List<GameItem>();
            foreach (GameItem item in game.Items)
            {
                if (!item.Avalible) { filteredList.Add(item); }
            }
            foreach (GameItem item in filteredList)
            {
                game.Items.Remove(item);
            }
        }
        private void CleanUpDemons()
        {
            List<Demon> filteredList = new List<Demon>();
            foreach (Demon demon in game.Demons)
            {
                if (!demon.Alive) { filteredList.Add(demon); }
            }
            foreach (Demon demon in filteredList)
            {
                game.Demons.Remove(demon);
            }
        }
        public void UpdateGameState(long timePassed) 
        {
            UpdateDemons(timePassed);
            CleanUpDemons();
            CleanUpGameItems();
        }
        public void PlayerDirectInteractionLogic() 
        {
            List<GameItem> nearbyItems = GetGameItemsWithinDistance(game.Player.Position, 1.0);
            foreach (GameItem item in nearbyItems) 
            {
                switch (item.Type)
                {
                    case GameItem.ItemType.Door:
                        item.Interact();
                        game.PlaySoundEffect(Game.SoundEffectType.Door);
                        break;
                    case GameItem.ItemType.LevelExit:
                        item.Interact();
                        game.PlaySoundEffect(Game.SoundEffectType.Door);
                        game.Exited = true;
                        break;
                    default:
                        break;
                }
            }
        }
        public void PlayerIndirectInteractionLogic() 
        {
            List<GameItem> nearbyItems = GetGameItemsWithinDistance(game.Player.Position, 0.0);
            foreach (GameItem item in nearbyItems)
            {
                switch (item.Type)
                {
                    case GameItem.ItemType.Ammo:
                        game.PlaySoundEffect(Game.SoundEffectType.ItemPickup);
                        item.Interact();
                        game.Player.PickUpAmmo(5);
                        break;
                    case GameItem.ItemType.Medkit:
                        game.PlaySoundEffect(Game.SoundEffectType.ItemPickup);
                        item.Interact();
                        game.Player.PickUpHealth(25);
                        break;
                    case GameItem.ItemType.BFGCell:
                        game.PlaySoundEffect(Game.SoundEffectType.ItemPickup);
                        item.Interact();
                        game.Player.PickUpBFGCell(1);
                        break;
                    case GameItem.ItemType.ToxicWaste:
                        game.PlaySoundEffect(Game.SoundEffectType.ItemPickup);
                        game.Player.TakeDamage(5);
                        break;
                    default:
                        break;
                }
            }
        }
        public void DemonIndirectInteractionLogic(Demon demon)
        {
            List<GameItem> nearbyItems = GetGameItemsWithinDistance(demon.Position, 0.0);
            foreach (GameItem item in nearbyItems)
            {
                switch (item.Type)
                {
                    case GameItem.ItemType.ToxicWaste:
                        demon.TakeDamage(5);
                        break;
                    default:
                        break;
                }
            }
        }
        public GameLogic(Game game) 
        {
            this.game = game;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Game doom = new Game();
            doom.LoadMapFromPlainText("maps/demo_map.txt");
            ConsoleRenderer render = new ConsoleRenderer(doom);
            GameLogic logic = new GameLogic(doom);
            doom.Run();
        }
    }
}
