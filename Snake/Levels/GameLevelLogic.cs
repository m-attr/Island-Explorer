using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Snake.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Snake
{
    internal class GameLevelLogic
    {
        private GamePlay form;
        private GameStateManager gameState;
        public IslandGeneration islandGeneration;
        public ConcurrentDictionary<Position, int> tileIDs;
        public TileSign tileSign;
        public Position tilePosition;
        public List<Position> signPositions;
        public TileButton tileButton;
        public Rewards reward;
        public TileKey tileKey;
        public List<Position> enemySpawnPositions;

        private int row;
        private int col;
        private int level;
        private int lives;

        public GameLevelLogic(GamePlay form, GameStateManager gameState, int lives)
        {
            this.form = form;
            this.gameState = gameState;
            this.lives = lives;
            this.tileIDs = form.gameStateManager.GetBoard().tileIDs;
            this.islandGeneration = form.gameStateManager.GetBoard().islandGeneration;
            this.signPositions = new List<Position>();
            this.reward = new Rewards(gameState.GetBoard());
            this.tileSign = new TileSign();
            this.tileButton = new TileButton();
            this.tileKey = new TileKey();
        }

        public void gotoNextLevel(int nextLevel)
        {
            level = nextLevel;
            if (nextLevel == 1) { levelOne(lives); }
            else if (nextLevel == 2) { levelTwo(lives); }
            else if (nextLevel == 3) {  levelThree(lives); }
            else if (nextLevel == 4) { levelFour(lives); }

            form.mode = "REST";
        }

        public void levelOne(int lives)
        {
            enemySpawnPositions = new List<Position>();
            enemySpawnPositions.Add(new Position(17, 22));
            enemySpawnPositions.Add(new Position(31, 37));

            // Spawn enemies at the defined positions
            if (lives > 0)
            {
                foreach (var spawnPosition in enemySpawnPositions)
                {
                    form.enemies.Add(new CharacterEnemyChaser(form, form.gameStateManager, spawnPosition.getRowNo(), spawnPosition.getColNo()));
                }
            }

            tilePosition = new Position(3, 28);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(34, 4);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(30, 23);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(26, 16);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(37, 20);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(33, 35);
            reward.SetAppleAtPosition(tilePosition);

            // Sub-Island Introduction
            Position signPosition1 = new Position(8, 23);
            signPositions.Add(signPosition1);
            form.gameStateManager.GetBoard().tileIDs[signPosition1] = 8;
            string signMessage1 = "Welcome to Island Explorer!\n" +
                               "Unravel hidden mysteries and solve various\n" +
                               "puzzles around each island to move to the next.\n\n" +
                               "Let's get started!\n" +
                               "Walk straight to the teleportation tile ahead.\n\n" +
                               "Oh! Don't forget to watch your back!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition1, signMessage1);

            Position teleportationTile1 = new Position(8, 32);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile1] = 9; // fixed teleport
            Position targetPosition1 = new Position(36,42); 
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile1, targetPosition1);

            Position signPosition2 = new Position(3, 27);
            signPositions.Add(signPosition2);
            form.gameStateManager.GetBoard().tileIDs[signPosition2] = 8;
            string signMessage2 = "Woah! You found an Coin!\n" +
                                  "Look! It seems like your score increased.\n" +
                                  "Let's try and find as many as we can! Maybe\n" +
                                  "It'll help us reach the next island?\n\n\n" +
                                  "                           - Friendly Helper";
            tileSign.AddSignMessage(signPosition2, signMessage2);

            // Main-Island
            Position signPosition3 = new Position(34, 39);
            signPositions.Add(new Position(34, 39));
            form.gameStateManager.GetBoard().tileIDs[signPosition3] = 8;
            string signMessage3 = "Hey! The teleportation worked!\n" +
                               "Let's scavange the island to find clues on how\n" +
                               "get to the next island.\n\n" +
                               "It seems like there's a slime up ahead!\n" +
                               "Don't let it catch you! You'll lose a life!\n\n" +
                               "Oh! Here's a hint for this island...\n" +
                               "Don't always be so tempted to jump into\n" +
                               "a teleportation tile, you might end up at\n" +
                               "a location not where you want to be...\n\n" +
                               "Good luck!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition3, signMessage3);


            Position teleportationTile2 = new Position(14, 21);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile2] = 9; // fixed teleport
            Position targetPosition2 = new Position(35, 4);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile2, targetPosition2);

            Position teleportationTile3 = new Position(19, 37);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile3] = 9; // fixed teleport
            Position targetPosition3 = new Position(33, 11);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile3, targetPosition3);

            Position teleportationTile4 = new Position(22, 40);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile4] = 9; // fixed teleport
            Position targetPosition4 = new Position(33, 11);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile4, targetPosition4);

            Position teleportationTile5 = new Position(25, 39);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile5] = 9; // fixed teleport
            Position targetPosition5 = new Position(26, 22);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile5, targetPosition5);

            Position teleportationTile6 = new Position(37, 43);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile6] = 9; // fixed teleport
            Position targetPosition6 = new Position(3, 25);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile6, targetPosition6);

            Position teleportationTile7 = new Position(21, 24);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile7] = 9; // fixed teleport
            Position targetPosition7 = new Position(26, 14);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile7, targetPosition7);

            Position teleportationTile8 = new Position(36, 3);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile8] = 9; // fixed teleport
            Position targetPosition8 = new Position(27, 34);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile8, targetPosition8);

            Position signPosition4 = new Position(32, 11);
            signPositions.Add(new Position(32, 11));
            form.gameStateManager.GetBoard().tileIDs[signPosition4] = 8;
            string signMessage4 = "Woah! Do you see that in the distance?\n" +
                                  "Looks like there's another token over there.\n" +
                                  "Let's try and find a teleporation tile around\n" +
                                  "the map to get there\n" +
                                  "You didn't happen to walked into\n" +
                                  "a fake tile right....?\n\n\n" +
                                  "                           - Friendly Helper";
            tileSign.AddSignMessage(signPosition4, signMessage4);
        }

        public void levelTwo(int lives)
        {
            // new island
            islandGeneration = new IslandGeneration(this.tileIDs,50,50,2);
            form.gameStateManager.GetBoard().UpdateTiles(this.tileIDs);
            signPositions.Clear();
            form.gameStateManager.GetBoard().tileTeleportationFixed.teleportationTargets.Clear();

            // new snake spawn
            tilePosition = new Position(33, 4);
            gameState.GetSnake().MoveTo(tilePosition);
            gameState.GetBoard().moveCamera(tilePosition.getRowNo() - 5, tilePosition.getColNo() - 10);

            //enemy spawn
            enemySpawnPositions = new List<Position>();
            form.enemies.Clear();
            enemySpawnPositions.Add(new Position(36, 19));
            enemySpawnPositions.Add(new Position(36, 30));
            enemySpawnPositions.Add(new Position(23, 33));
            enemySpawnPositions.Add(new Position(17, 15));
            enemySpawnPositions.Add(new Position(12, 32));
            enemySpawnPositions.Add(new Position(17, 7));

            // Spawn enemies at the defined positions
            if (lives > 0)
            {
                foreach (var spawnPosition in enemySpawnPositions)
                {
                    form.enemies.Add(new CharacterEnemyChaser(form, form.gameStateManager, spawnPosition.getRowNo(), spawnPosition.getColNo()));
                }
            }

            // reward positions
            reward = new Rewards(form.gameStateManager.GetBoard());
            tilePosition = new Position(34, 21);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(29, 6);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(26, 41);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(17, 6);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(4, 36);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(18, 20);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(38, 36);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(12, 13);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(39, 19);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(22, 30);
            reward.SetAppleAtPosition(tilePosition);

            // teleport positions
            Position teleportationTile1 = new Position(30, 19);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile1] = 9; // fixed teleport
            Position targetPosition1 = new Position(13, 30);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile1, targetPosition1);

            Position teleportationTile2 = new Position(39, 34);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile2] = 9; // fixed teleport
            Position targetPosition2 = new Position(3, 36);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile2, targetPosition2);

            Position teleportationTile3 = new Position(4, 34);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile3] = 9; // fixed teleport
            Position targetPosition3 = new Position(39, 35);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile3, targetPosition3);

            // explosion tiles
            tilePosition = new Position(35, 16);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(34, 17);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(33, 18);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(32, 17);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(26, 39);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(30, 45);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(29, 44);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(36, 17);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;

            // key position
            Position keyPosition = new Position(32, 46);
            form.gameStateManager.GetBoard().tileIDs[keyPosition] = 12;
            tileKey.AddKey(keyPosition);

            // button
            tilePosition = new Position(30,6);
            gameState.GetBoard().tileIDs[tilePosition] = 10;
            tileButton.AddButton(tilePosition);

            Position signPosition1 = new Position(33, 5);
            signPositions.Add(signPosition1);
            form.gameStateManager.GetBoard().tileIDs[signPosition1] = 8;
            string signMessage1 = "Woah! We're at the next island!\n" +
                               "It seems like collecting all the coins\n" +
                               "brings us to the next island!.\n\n" +
                               "Let's go explore this island!\n\n" +
                               "Oh no! The path ahead is blocked by spikes!\n" +
                               "That will definitly hurt if you touch it...\n" +
                               "Maybe that button will help us..\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition1, signMessage1);

            // spike wall
            for (int row = 33; row <= 36; row++)
            {
                tilePosition = new Position(row, 12);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }

            Position signPosition2 = new Position(32, 13);
            signPositions.Add(signPosition2);
            form.gameStateManager.GetBoard().tileIDs[signPosition2] = 8;
            string signMessage2 = "Nice, it worked!\n" +
                               "Another dangerous tile is ahead, be sure\n" +
                               "be careful and go around it, while making\n" +
                               "sure you also avoid the slimes!\n\n" +
                               "The islands are getting harder to traverse..\n" +
                               "Hang in there!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition2, signMessage2);

            // key sign
            Position signPosition3 = new Position(31, 46);
            signPositions.Add(signPosition3);
            form.gameStateManager.GetBoard().tileIDs[signPosition3] = 8;
            string signMessage3 = "Woah, a key?\n" +
                               "I think I saw a some spikes earth itself back\n" +
                               "into the ground west from here...\n\n" +
                               "Go check it out!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition3, signMessage3);


            // spike wall
            for (int row = 14; row <= 18; row++)
            {
                tilePosition = new Position(row, 9);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }

            Position signPosition4 = new Position(16, 10);
            signPositions.Add(signPosition4);
            form.gameStateManager.GetBoard().tileIDs[signPosition4] = 8;
            string signMessage4 = "Seems like getting the key did open something!\n" +
                               "Let's get that coin and get out of here!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition4, signMessage4);

            // redraw to change from level 1 map to level 2
            form.gameStateManager.UpdateRewards(reward);
            gameState.GetBoard().DrawVisibleAreaRaw();
        }

        public void levelThree(int lives)
        {
            islandGeneration = new IslandGeneration(this.tileIDs, 50, 50, 12);
            form.gameStateManager.GetBoard().UpdateTiles(this.tileIDs);
            signPositions.Clear();
            form.gameStateManager.GetBoard().tileTeleportationFixed.teleportationTargets.Clear();

            // spawn
            tilePosition = new Position(3, 25);
            gameState.GetSnake().MoveTo(tilePosition);
            gameState.GetBoard().moveCamera(tilePosition.getRowNo() - 5, tilePosition.getColNo() - 10);

            // rewards
            reward = new Rewards(form.gameStateManager.GetBoard());
            tilePosition = new Position(13, 30);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(16, 17);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(21, 19);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(22, 25);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(22, 29);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(27, 40);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(30, 31);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(31, 30);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(30, 26);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(43, 33);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(28, 10);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(33, 20);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(40, 23);
            reward.SetAppleAtPosition(tilePosition);

            // enemies
            enemySpawnPositions = new List<Position>();
            form.enemies.Clear();
            enemySpawnPositions.Add(new Position(11, 23));
            enemySpawnPositions.Add(new Position(7, 35));
            enemySpawnPositions.Add(new Position(23, 15));
            enemySpawnPositions.Add(new Position(27, 44));
            enemySpawnPositions.Add(new Position(29, 32));
            enemySpawnPositions.Add(new Position(30, 30));
            enemySpawnPositions.Add(new Position(43, 34));
            enemySpawnPositions.Add(new Position(30, 34));
            enemySpawnPositions.Add(new Position(40, 22));

            // Spawn enemies at the defined positions
            if (lives > 0)
            {
                foreach (var spawnPosition in enemySpawnPositions)
                {
                    form.enemies.Add(new CharacterEnemyChaser(form, form.gameStateManager, spawnPosition.getRowNo(), spawnPosition.getColNo()));
                }
            }

            // explosion
            tilePosition = new Position(11, 24);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(13, 35);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(15, 36);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(17, 34);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(22, 17);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(17, 13);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(15, 13);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(29, 44);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(27, 30);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(32, 35);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(31, 34);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(36, 31);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(37, 37);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(41, 35);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(40, 32);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(36, 25);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(33, 18);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(42, 22);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(44, 24);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;

            // teleport
            Position teleportationTile1 = new Position(20, 13);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile1] = 9; // fixed teleport
            Position targetPosition1 = new Position(26, 48);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile1, targetPosition1);
            Position teleportationTile2 = new Position(30, 44);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile2] = 9; // fixed teleport
            Position targetPosition2 = new Position(11, 31);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile2, targetPosition2);
            Position teleportationTile3 = new Position(28, 36);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile3] = 9; // fixed teleport
            Position targetPosition3 = new Position(27, 11);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile3, targetPosition3);
            Position teleportationTile4 = new Position(28, 8);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile4] = 9; // fixed teleport
            Position targetPosition4 = new Position(38, 23);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile4, targetPosition4);


            // spikes
            for (int row = 10; row <= 12; row++)
            {
                tilePosition = new Position(row, 32);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }
            for (int col = 21; col <= 29; col++)
            {
                tilePosition = new Position(25, col);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }
            for (int row = 26; row <= 29; row++)
            {
                tilePosition = new Position(row, 41);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }

            // key
            Position keyPosition = new Position(7, 36);
            form.gameStateManager.GetBoard().tileIDs[keyPosition] = 12;
            tileKey.AddKey(keyPosition);

            // button
            tilePosition = new Position(28, 40);
            gameState.GetBoard().tileIDs[tilePosition] = 10;
            tileButton.AddButton(tilePosition);
            tilePosition = new Position(43, 35);
            gameState.GetBoard().tileIDs[tilePosition] = 10;
            tileButton.AddButton(tilePosition);

            // sign
            Position signPosition1 = new Position(3, 24);
            signPositions.Add(signPosition1);
            form.gameStateManager.GetBoard().tileIDs[signPosition1] = 8;
            string signMessage1 = "Nice! We're at the next island!\n" +
                               "This island is a lot more complex than\n" +
                               "the previous 2, keep your gaurd up!\n\n" +
                               "There's a slime up ahead that you can't see,\n" +
                               "Take your time to slowly lure it in so you.\n" +
                               "can avoid it!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition1, signMessage1);

            Position signPosition2 = new Position(24, 21);
            signPositions.Add(signPosition2);
            form.gameStateManager.GetBoard().tileIDs[signPosition2] = 8;
            string signMessage2 = "Urgh! Another roadblock..\n" +
                               "Maybe there's a key that could help us like\n" +
                               "on the last island...\n\n" +
                               "Let's try going east, maybe there's something\n" +
                               "there that can help us\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition2, signMessage2);

            Position signPosition3 = new Position(26, 29);
            signPositions.Add(signPosition3);
            form.gameStateManager.GetBoard().tileIDs[signPosition3] = 8;
            string signMessage3 = "Phew! We were able to get the key\n" +
                               "without getting caught! Be careful, \n" +
                               "there are twice as many slimes as before!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition3, signMessage3);

            Position signPosition4 = new Position(12, 31);
            signPositions.Add(signPosition4);
            form.gameStateManager.GetBoard().tileIDs[signPosition4] = 8;
            string signMessage4 = "We need to find a way to get over there..\n" +
                               "Let's continue exploring!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition4, signMessage4);





            gameState.UpdateRewards(reward);
            gameState.GetBoard().DrawVisibleAreaRaw();
        }

        public void levelFour(int lives)
        {
            islandGeneration = new IslandGeneration(this.tileIDs, 50, 50, 100);
            form.gameStateManager.GetBoard().UpdateTiles(this.tileIDs);
            signPositions.Clear();
            form.gameStateManager.GetBoard().tileTeleportationFixed.teleportationTargets.Clear();

            // spawn
            tilePosition = new Position(4, 32);
            gameState.GetSnake().MoveTo(tilePosition);
            gameState.GetBoard().moveCamera(tilePosition.getRowNo() - 5, tilePosition.getColNo() - 10);

            // rewards
            reward = new Rewards(form.gameStateManager.GetBoard());
            tilePosition = new Position(39, 32);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(33, 33);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(39, 37);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(7, 20);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(5, 18);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(45, 28);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(44, 35);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(41, 15);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(40, 14);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(30, 24);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(28, 24);
            reward.SetAppleAtPosition(tilePosition);
            tilePosition = new Position(27, 18);
            reward.SetAppleAtPosition(tilePosition);


            // enemies
            enemySpawnPositions = new List<Position>();
            form.enemies.Clear();
            enemySpawnPositions.Add(new Position(36, 31));
            enemySpawnPositions.Add(new Position(37, 40));
            enemySpawnPositions.Add(new Position(17, 38));
            enemySpawnPositions.Add(new Position(22, 10));
            enemySpawnPositions.Add(new Position(45, 29));
            enemySpawnPositions.Add(new Position(21, 32));
            enemySpawnPositions.Add(new Position(32, 13));

            // Spawn enemies at the defined positions
            if (lives > 0)
            {
                foreach (var spawnPosition in enemySpawnPositions)
                {
                    form.enemies.Add(new CharacterEnemyChaser(form, form.gameStateManager, spawnPosition.getRowNo(), spawnPosition.getColNo()));
                }
            }

            // explosion
            tilePosition = new Position(36, 34);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(36, 36);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(38, 34);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(30, 31);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(44, 31);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(43, 32);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(40, 15);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(41, 14);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(38, 19);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;
            tilePosition = new Position(38, 21);
            form.gameStateManager.GetBoard().tileIDs[tilePosition] = 5;

            // teleport
            Position teleportationTile1 = new Position(9, 32);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile1] = 9; // fixed teleport
            Position targetPosition1 = new Position(37, 35);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile1, targetPosition1);
            Position teleportationTile2 = new Position(36, 41);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile2] = 9; // fixed teleport
            Position targetPosition2 = new Position(29, 22);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile2, targetPosition2);
            Position teleportationTile3 = new Position(17, 39);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile3] = 9; // fixed teleport
            Position targetPosition3 = new Position(9, 18);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile3, targetPosition3);
            Position teleportationTile4 = new Position(42, 36);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile4] = 9; // fixed teleport
            Position targetPosition4 = new Position(32, 39);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile4, targetPosition4);
            Position teleportationTile5 = new Position(18, 5);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile5] = 9; // fixed teleport
            Position targetPosition5 = new Position(45, 34);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile5, targetPosition5);
            Position teleportationTile6 = new Position(4, 22);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile6] = 9; // fixed teleport
            Position targetPosition6 = new Position(38, 18);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile6, targetPosition6);
            Position teleportationTile7 = new Position(30, 20);
            form.gameStateManager.GetBoard().tileIDs[teleportationTile7] = 9; // fixed teleport
            Position targetPosition7 = new Position(20, 20);
            form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile7, targetPosition7);

            // spikes
            for (int col = 32; col <= 37; col++)
            {
                tilePosition = new Position(40, col);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }
            for (int row = 43; row <= 45; row++)
            {
                tilePosition = new Position(row, 30);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }
            for (int row = 17; row <= 22; row++)
            {
                tilePosition = new Position(row, 36);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }
            for (int col = 16; col <= 18; col++)
            {
                tilePosition = new Position(25, col);
                gameState.GetBoard().tileIDs[tilePosition] = 7; // Set spike tiles
            }

            // key
            Position keyPosition = new Position(6, 22);
            form.gameStateManager.GetBoard().tileIDs[keyPosition] = 12;
            tileKey.AddKey(keyPosition);

            // button
            tilePosition = new Position(32, 42);
            gameState.GetBoard().tileIDs[tilePosition] = 10;
            tileButton.AddButton(tilePosition);

            // sign
            Position signPosition1 = new Position(4, 31);
            signPositions.Add(signPosition1);
            form.gameStateManager.GetBoard().tileIDs[signPosition1] = 8;
            string signMessage1 = "We're finally here the last island!\n" +
                               "I was able to scout the island, and all\n" +
                               "I can say is, stay calm and RUN, there are\n" +
                               "slimes every step you take!\n\n" +
                               "I won't be able to guide you, so be sure\n" +
                               "to remember what I've taught you!\n\n" +
                               "Push through this and you've earn\n" +
                               "the the title os MASTER EXPLORER!\n" +
                               "Good Luck!\n\n\n" +
                               "                             - Friendly Helper";
            tileSign.AddSignMessage(signPosition1, signMessage1);

            gameState.UpdateRewards(new Rewards(2, form.gameStateManager.GetBoard()));
            gameState.GetBoard().DrawVisibleAreaRaw();
        }

        public void ChangeSpikeTilesToGrassDOWN(int row, int maxRow, int col)
        {
            // Assuming spike tiles have an ID of 7 and grass tiles have an ID of 1
            for (int rows = row; rows <= maxRow; rows++)
            {
                Position spikePosition = new Position(rows, col);
                if (gameState.GetBoard().tileIDs.ContainsKey(spikePosition) &&
                    gameState.GetBoard().tileIDs[spikePosition] == 7)
                {
                    gameState.GetBoard().tileIDs[spikePosition] = 1; // Change to grass
                }
            }

            gameState.GetBoard().DrawVisibleAreaRaw();
        }

        public void ChangeSpikeTilesToGrassCOL(int col, int maxCol, int row)
        {
            // Assuming spike tiles have an ID of 7 and grass tiles have an ID of 1
            for (int cols = col; cols <= maxCol; cols++)
            {
                Position spikePosition = new Position(row, cols);
                if (gameState.GetBoard().tileIDs.ContainsKey(spikePosition) &&
                    gameState.GetBoard().tileIDs[spikePosition] == 7)
                {
                    gameState.GetBoard().tileIDs[spikePosition] = 1; // Change to grass
                }
            }

            gameState.GetBoard().DrawVisibleAreaRaw();
        }

        public void ChangeKeyTileToGrass(Position keyPosition)
        {
            // Change the key tile to grass
            if (gameState.GetBoard().tileIDs.ContainsKey(keyPosition))
            {
                gameState.GetBoard().tileIDs[keyPosition] = 1; // Change to grass
            }

            gameState.GetBoard().DrawVisibleAreaRaw(); // Redraw the board to reflect changes
        }
    }
}