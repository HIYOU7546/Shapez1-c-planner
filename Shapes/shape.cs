using d = System.ComponentModel.DescriptionAttribute;

namespace Shapes
{
    public class Shape
    {
        public enum cornerOptions
        {
            [d("Red Square")] rR, [d("Green Square")] rG, [d("Blue Square")] rB, [d("Yellow Square")] rY, [d("Magenta Square")] rM, [d("Cyan Square")] rC, [d("White Square")] rW, [d("Uncolored Square")] rU,
            [d("Red Circle")] cR, [d("Green Circle")] cG, [d("Blue Circle")] cB, [d("Yellow Circle")] cY, [d("Magenta Circle")] cM, [d("Cyan Circle")] cC, [d("White Circle")] cW, [d("Uncolored Circle")] cU,
            [d("Red Star")] sR, [d("Green Star")] sG, [d("Blue Star")] sB, [d("Yellow Star")] sY, [d("Magenta Star")] sM, [d("Cyan Star")] sC, [d("White Star")] sW, [d("Uncolored Star")] sU,
            [d("Red Fan")] fR, [d("Green Fan")] fG, [d("Blue Fan")] fB, [d("Yellow Fan")] fY, [d("Magenta Fan")] fM, [d("Cyan Fan")] fC, [d("White Fan")] fW, [d("Uncolored Fan")] fU,
            [d("Empty Space")] empty
        }

        private string[,] shapeParts = new string[4, 4];

        [d("Intilizes a full shape")]
        public Shape(shapeCorner tL, shapeCorner tR, shapeCorner bL, shapeCorner bR)
        {
            //intilizes the shapeParts array to have the top Left part of the shape
            shapeParts[0, 0] = tL.l1;
            shapeParts[1, 0] = tL.l2;
            shapeParts[2, 0] = tL.l3;
            shapeParts[3, 0] = tL.l4;

            //intilizes the shapeParts array to have the top Right part of the shape
            shapeParts[0, 1] = tR.l1;
            shapeParts[1, 1] = tR.l2;
            shapeParts[2, 1] = tR.l3;
            shapeParts[3, 1] = tR.l4;

            //intilizes the shapeParts array to have the bottom Left part of the shape
            shapeParts[0, 2] = bL.l1;
            shapeParts[1, 2] = bL.l2;
            shapeParts[2, 2] = bL.l3;
            shapeParts[3, 2] = bL.l4;

            //intilizes the shapeParts array to have the bottom Right part of the shape
            shapeParts[0, 3] = bR.l1;
            shapeParts[1, 3] = bR.l2;
            shapeParts[2, 3] = bR.l3;
            shapeParts[3, 3] = bR.l4;
        }

        [d("Get the tier of the shape")]
        public string[] GetTier([d("The tier of the shape")] int level)
        {
            return new string[] { shapeParts[level, 0] + shapeParts[level, 1] + shapeParts[level, 2] + shapeParts[level, 3] };
        }

        [d("Get all tiers of a specific piece")]
        public string[,] getPiece([d("The part of the shape")] int piece)
        {
            return new string[,] { { shapeParts[0, piece] }, { shapeParts[1, piece] }, { shapeParts[2, piece] }, { shapeParts[3, piece] } };
        }

        public enum Half { left, right };
        [d("Get all tiers of a half of the shape")]
        public string[,] getHalf([d("The half of the shape you want to get")] Half half)
        {
            if (half == Half.left)
            {
                return new string[,] { { shapeParts[0, 0], shapeParts[0, 2] }, { shapeParts[1, 0], shapeParts[1, 2] }, { shapeParts[2, 0], shapeParts[2, 2] }, { shapeParts[3, 0], shapeParts[3, 2] } };
            }
            else if (half == Half.right)
            {
                return new string[,] { { shapeParts[0, 1], shapeParts[0, 3] }, { shapeParts[1, 1], shapeParts[1, 3] }, { shapeParts[2, 1], shapeParts[2, 3] }, { shapeParts[3, 1], shapeParts[3, 3] } };
            }
            else
            {
                return new string[,] { { "error" } };
            }
        }

        [d("Structure to define a corner of a shape")]
        public struct shapeCorner
        {
            string[] shapeBase = new string[4];
            public string l1 { get; set; } = "empty";
            public string l2 { get; set; } = "empty";
            public string l3 { get; set; } = "empty";
            public string l4 { get; set; } = "empty";

            public shapeCorner(cornerOptions l1, cornerOptions l2, cornerOptions l3, cornerOptions l4)
            {
                this.l1 = l1.ToString();
                this.l2 = l2.ToString();
                this.l3 = l3.ToString();
                this.l4 = l4.ToString();
            }

            public shapeCorner(cornerOptions l1, cornerOptions l2, cornerOptions l3)
            {
                this.l1 = l1.ToString();
                this.l2 = l2.ToString();
                this.l3 = l3.ToString();
            }

            public shapeCorner(cornerOptions l1, cornerOptions l2)
            {
                this.l1 = l1.ToString();
                this.l2 = l2.ToString();
            }

            public shapeCorner(cornerOptions l1)
            {
                this.l1 = l1.ToString();
            }
        }
    }
}