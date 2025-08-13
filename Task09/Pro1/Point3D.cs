using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Task09.Pro1
{
    internal class Point3D :ICloneable   , IComparable
    {
        #region Properties
        public int X {  get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        #endregion

        #region Constructors

        public Point3D(int x)
        {
            X = x;
        }
        public Point3D(int x , int y):this(x)
        {
            Y = y;  
        }
        public Point3D(int x, int y, int z) : this(x, y)
        {
            Z = z;
        }

        public Point3D() { }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public int CompareTo(object? obj)
        {
            if (obj == null) return 0;
            else
            {
                Point3D P = (Point3D)obj;
                if (X > P.X) return 1;
                else if (X < P.X) return -1;
                else
                {
                    if (Y > P.Y) return 1;
                    else if(Y < P.Y) return -1;
                    else return 0;
                }

            }
        }

        public object Clone()
        {
            return new Point3D()
            {
                X = X,
                Y = Y,
                Z = Z
            };
        }
        #endregion

        #region Operator OverLoading
        public static bool operator ==(Point3D left, Point3D right)
        {
            bool flage = true;
            if (left?.X == right?.X) { if (left?.Y == right?.Y) flage = (left?.Z == right?.Z); }
            else flage = false;
            return flage;
        }

        public static bool operator !=(Point3D left, Point3D right)
        {
            bool flage = true;
            if (left?.X != right?.X) flage = false;
            else { if (left?.Y == right?.Y) flage = (left?.Z == right?.Z); }
            return flage;
        }

        #endregion
    }
}
