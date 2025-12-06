using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    internal class GameStateManager
    {
        private CharacterEnemyChaser enemyChaser;
        private CharacterPlayer mySnake;
        private Board mainBoard;
        private Rewards rewards;
        private MiniMap miniMap;

        private int currentLevel;
        private string levelstate;
        public GameStateManager(GamePlay form, CharacterPlayer snake, Board board, Rewards rewards)
        {
            this.mySnake = snake;
            this.mainBoard = board;
            this.rewards = rewards;
            this.currentLevel = 1;
        }

        public CharacterPlayer GetSnake() => mySnake;
        public CharacterEnemyChaser GetEnemyChaser() => enemyChaser;
        public Board GetBoard() => mainBoard;
        public Rewards GetRewards() => rewards;
        public int GetLevel() => currentLevel;

        public void UpdateSnake(CharacterPlayer snake) => mySnake = snake;
        public void UpdateBoard(Board board) => mainBoard = board;
        public void UpdateRewards(Rewards rewards) => this.rewards = rewards;
        public void UpdateLevel(int level) => currentLevel = level;
    }
}
