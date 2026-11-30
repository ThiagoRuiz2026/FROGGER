namespace ROGGER
{
    public static class Program
    {
        public static void Main()
        {
            using (Game1 Juego = new Game1())
            {
                Juego.Run();
            }
        }
    }
}