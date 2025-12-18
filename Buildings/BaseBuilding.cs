using Shapes;

namespace Buildings
{
    public class BaseBuilding
    {
        private int blueprintCost;
        public BaseBuilding(int blueprintCost, Shape input)
        {
            this.blueprintCost = blueprintCost;
        }
    }
}