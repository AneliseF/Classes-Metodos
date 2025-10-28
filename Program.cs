using Csv2.Classe;
internal class Program
{
    
    private static void Main(string[] args)
    {   
        Executar();
        void Executar()
        {
            string arq = @"C:\Users\2025106346\Documents\arquivo.csv";
            string[] linhas = LerArquivo(arq);

            foreach (string linha in linhas)
            {
                //Console.WriteLine(linha);
                string[] colunas = linha.Split(';');
                //irá retornar as colunas

                //utilizando FOR mostrar colunas

                for (int i = 0; i < colunas.Length; i++)
                {
                    Console.Write($"{colunas[i].PadRight(10)}");
                }
                Console.WriteLine();
            }
        }
        string[] LerArquivo(string arquivo)
        {
            try
            {
                string[] linhas = File.ReadAllLines(arquivo);
                return linhas;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao ler arquivo| {ex.ToString()}");
                return new string[] { };
            }
        }
        
        
        var aluno1 = new Aluno();
        aluno1.RA = "2025123";
        aluno1.Nome = "Anelise";
        aluno1.Nota1Bim = 7.5;
        aluno1.Nota2Bim = 8.5;

        void ExibirInfoAluno (Aluno aluno)
        {
            Console.WriteLine($"R.A: {aluno.RA}");
            Console.WriteLine($"Nome: {aluno.Nome}");
            Console.WriteLine($"Nota 1: {aluno.Nota1Bim}");
            Console.WriteLine($"Nota 2: {aluno.Nota2Bim}");

        }
        //Criar Método para retornar um Aluno
        //Solicitar Info via Console.ReadLine

        void RetornarAluno(Aluno aluno, string nome)
        {
            Console.WriteLine("");
            Console.ReadLine();
        }
    }
    
}
