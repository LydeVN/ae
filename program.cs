using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AssembleeNClass;

class Program
{
    static void Main()
    {
        List<string> deputee = new List<string> { "Garen", "Darius", "Morde" };
        Dictionary<string, bool> votants = new Dictionary<string, bool>();
        votants.Add("Garen", true);
        votants.Add("Darius", false);
        votants.Add("Morde", true) ;

        AssembleeNationale assemblee2025 = new AssembleeNationale(deputee, votants);

        bool voteLoiResult = assemblee2025.VoterLoi(votants);
        Console.WriteLine(voteLoiResult);

       


    }
}