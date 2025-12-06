using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Snake
{
    class Rewards
    {
        List<Position> appleList;
        Board mainBoard;

        public Rewards(int size, Board mainBoard)
        {
            this.mainBoard = mainBoard;
            appleList = new List<Position>();
            GenerateApples(size);
        }

        public Rewards(Board mainBoard) { this.mainBoard = mainBoard; appleList = new List<Position>(); }

        private void GenerateApples(int size)
        {
            for (int i = 0; i < size; i++)
            {
                int rowNo, colNo;

                // Generate an apple at random position but not duplicated and ensure it's on a grass tile
                do
                {
                    rowNo = (new Random()).Next(2, mainBoard.getMaxRowNo());
                    colNo = (new Random()).Next(2, mainBoard.getMaxColNo());
                } while (isDuplicate(rowNo, colNo) || !IsValidTile(rowNo, colNo));

                appleList.Add(new Position(rowNo, colNo));
            }
        }

        public void SetAppleAtPosition(Position position)
        {
            // Check if the position is valid and not already occupied
            if (IsValidTile(position.getRowNo(), position.getColNo()) && !isDuplicate(position.getRowNo(), position.getColNo()))
            {
                appleList.Add(position); // Add the apple at the specified position
                mainBoard.tileIDs[position] = 1; 
            }
            else
            {
                Console.WriteLine($"{position.getRowNo()},{position.getColNo()}");
                throw new InvalidOperationException("Invalid position for placing an apple.");
            }
        }

        private bool IsValidTile(int row, int col)
        {
            Position position = new Position(row, col);
            return mainBoard.tileIDs.ContainsKey(position) &&
                   (mainBoard.tileIDs[position] == 1 || mainBoard.tileIDs[position] == 3); // Check if the tile ID is 1 (grass) or 3 (flower)
        }

        private Boolean isDuplicate(int row, int col)
        {
            foreach (var apple in appleList)
            {
                if (apple.getRowNo() == row && apple.getColNo() == col)
                    return true;
            }
            return false;
        }

        public void draw()
        {
            foreach (var apple in appleList)
            {
                mainBoard.draw(apple, Properties.Resources.Coin);
            }
        }

        public Boolean checkIFSnakeHeadEatApple(Position snakeHead)
        {
            foreach (var apple in appleList)
            {
                if (snakeHead.getRowNo() == apple.getRowNo() && snakeHead.getColNo() == apple.getColNo())
                    return true;
            }
            return false;
        }

        public int eatAppleAtPostion(Position p)
        {
            for (int i = 0; i < appleList.Count; i++)
            {
                if (appleList[i].getRowNo() == p.getRowNo() && appleList[i].getColNo() == p.getColNo())
                {
                    appleList.RemoveAt(i); // Remove the apple from the list
                    return 50; // 50 points per eaten apple
                }
            }
            return 0; // No points if no apple was eaten
        }

        public Position GetNearestApple(Position snakeHead)
        {
            Position nearestApple = null;
            double minDistance = double.MaxValue;

            foreach (var apple in appleList)
            {
                double distance = Math.Sqrt(Math.Pow(apple.getRowNo() - snakeHead.getRowNo(), 2) +
                                             Math.Pow(apple.getColNo() - snakeHead.getColNo(), 2));

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestApple = apple;
                }
            }

            return nearestApple; // Return the nearest apple's position
        }

        public Boolean noMoreApples()
        {
            if (appleList.Count > 0)
                return false;
            else
                return true;
        }
    }
}
