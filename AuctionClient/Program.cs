using AuctionClient.Forms;

namespace AuctionClient
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new ClientForm());
        }
    }
}