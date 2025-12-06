using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    public class PerlinNoise
    {
        private int[] permutation;
        private static readonly int[] p = new int[512]; // only in constructor

        public PerlinNoise(int seed)
        {
            permutation = new int[256];
            Random rand = new Random(seed);

            for (int i = 0; i < 256; i++)
            {
                permutation[i] = i;
            }

            // Shuffle the permutation array -> prevent any reptitiveness
            for (int i = 0; i < 256; i++)
            {
                int j = rand.Next(256);
                int temp = permutation[i];
                permutation[i] = permutation[j];
                permutation[j] = temp;
            }

            for (int i = 0; i < 512; i++)
            {
                p[i] = permutation[i % 256];
            }
        }


        // Generates a noise value specific to a (x,y) coordinate
        public double Noise(double x, double y)
        {
            // Initialise the array size for both x and y coordinates
            int xi = (int)Math.Floor(x) & 255;
            int yi = (int)Math.Floor(y) & 255;

            x -= Math.Floor(x); // rounds to nearest integer
            y -= Math.Floor(y);

            // Obtains fracitional parts of x & y -> Fade() is applied to avoid abrupt changes 
            double u = Fade(x); 
            double v = Fade(y);


            // Obtains gradient index for the four corners of the grid cell at (x,y)
            int aa = p[p[xi] + yi];
            int ab = p[p[xi] + yi + 1];
            int ba = p[p[xi + 1] + yi];
            int bb = p[p[xi + 1] + yi + 1];

            // Using Grad(index,x,y) : gradient vector based on index retrieved from permutation array
            // x1 -> aa & ab of grid cell using v as the interpolation factor : smooth transition in the left vertical direction
            // x2 -> ba & bb of grid cell using v as the interpolation factor : smooth transition in the right vertical direction
            double x1 = LinearInterpolation(Grad(aa, x, y), Grad(ab, x, y - 1), v); // y - direction -> use v as t
            double x2 = LinearInterpolation(Grad(ba, x - 1, y), Grad(bb, x - 1, y - 1), v); // y - direction -> use v as t

            // Normalize input into output from using linear interpolation [0, 1]
            return (LinearInterpolation(x1, x2, u) + 1) / 2; // Final interpolation is performed on the x-axis -> use u as t
        }

        // Smoothens value t based on quintic curve
        private double Fade(double t) => t * t * t * (t * (t * 6 - 15) + 10); // Smoothens values != 0, 1 using quintic equation; smooth graph -> values arrive smoother towards 0 or 1

        // Blend gradient 
        private double LinearInterpolation(double a, double b, double t) => a + t * (b - a); // Uses linear interpolation to combine 2 values based on point parameter t 

        // PURPOSE : Finds dot product of given weighted average vector gradient x1,x2
        // Extracts last 2 bits of hash
        // Depending on h, assigns either x or y to u and v
        private double Grad(int hash, double x, double y)
        {
            int h = hash & 3; // Convert low 2 bits of hash code
            double u, v;

            switch (h)
            {
                case 0:
                    u = x; v = y; break; // Gradient value 1-2
                case 1:
                    u = x; v = -y; break; // Gradient value 1-2
                case 2:
                    u = -x; v = y; break; // Gradient value 1-2
                case 3:
                    u = -x; v = -y; break; // Gradient value 1-2
                default:
                    u = 0; v = 0; break; // Fallback case (should not occur)
            }

            return u + v; // Return the dot product
        }
    }
}
