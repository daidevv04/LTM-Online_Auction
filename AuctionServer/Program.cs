using AuctionServer.Forms;

namespace AuctionServer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new ServerForm());
        }
    }
}