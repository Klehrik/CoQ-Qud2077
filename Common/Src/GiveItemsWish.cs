using XRL;
using XRL.Wish;

namespace Qud2077.GiveItems
{
    [HasWishCommand]
    class Qud2077_GiveItems
    {
        [WishCommand("Qud2077_giveitems", null)]
        public static void GiveItems()
        {
            string[] list = {
                "Qud2077_CockatriceOptics",
                "Qud2077_Cyberdeck",
                "Qud2077_Kerenzikov",
                "Qud2077_Microrotors",
                "Qud2077_CarbideMantisBlade",
                "Qud2077_FulleriteMantisBlade",
                "Qud2077_CrysteelMantisBlade",
            };
            var p = The.Player;
            foreach (string i in list)
            {
                p.ReceiveObject(i, 1);
            }
        }
    }
}