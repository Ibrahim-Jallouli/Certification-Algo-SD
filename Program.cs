using Certification_Algo_SD._01_Complexite.BigO;
using Certification_Algo_SD._02_StructuresLineaires.Tableaux;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main(string[] args)
    {
        ExemplesSimples exp = new ExemplesSimples(3);

        exp.PrintElement(0);
        exp.PrintElements();
        exp.PrintCombinaison();

        TableauxStatiques numbers = new TableauxStatiques(5);

        numbers.AddElement(10);
        numbers.AddElement(20);
        numbers.AddElement(30);
        numbers.AddElement(40);

        numbers.Print();
        numbers.AddElementAtIndex(0, 90);
        numbers.Print();
    }
}