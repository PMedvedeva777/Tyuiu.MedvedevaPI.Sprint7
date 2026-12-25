namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain_MPI());
        }
    }
}
