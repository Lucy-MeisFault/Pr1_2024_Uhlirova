
class MainClass
{
    public static void Main(string[] args)
    {
        int[] levyHorni = { -1, 2 };
        int[] rozmery = { 2, 3 };

        // doplňte

        int[] pravyHorni = new int[] { levyHorni[0] + rozmery[0], levyHorni[1] };
        int[] levyDolni = new int[] { levyHorni[0] + rozmery[0], levyHorni[1] + rozmery[1] };
        int[] pravyDolni = new int[] { levyHorni[0] + rozmery[0], levyHorni[1] + rozmery[1] };
        // vypište

        Console.WriteLine("Obdélník s levým horním rohem na pozici " + levyHorni[0] + ", " + levyHorni[1] + " má další rohy " + pravyHorni[0] + ", " + pravyHorni[1] + ", " + levyDolni[0] + ", " + levyDolni[1] + " a " + pravyDolni[0] + ", " + pravyDolni[1]);
    }
}