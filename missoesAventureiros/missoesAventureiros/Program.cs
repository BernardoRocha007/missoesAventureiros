using missoesAventureiros.Models;
using missoesAventureiros.Repositories;

var repo = new MissaoRepository();

while (true)
{
    Console.WriteLine("\n--- QUADRO DE MISSÕES (GUILD BOARD) ---");
    Console.WriteLine("1. Inserir Nova Missão");
    Console.WriteLine("2. Importar Missões do Rei (CSV)");
    Console.WriteLine("3. Ver Missões Pendentes");
    Console.WriteLine("4. Concluir Missão (ID)");
    Console.WriteLine("5. CRISE ECONÔMICA (Corte Rank S)");
    Console.WriteLine("6. Limpar Missões Concluídas");
    Console.WriteLine("0. Sair");
    Console.Write("Escolha: ");
    string op = Console.ReadLine();

    try
    {
        if (op == "0") break;
        switch (op)
        {
            case "1":
                Console.Write("Título: "); string t = Console.ReadLine();
                Console.Write("Dificuldade (S, A, B, C, D): "); string d = Console.ReadLine();
                Console.Write("Recompensa: "); decimal r = decimal.Parse(Console.ReadLine());
                repo.Inserir(new Missao(t, d, r));
                Console.WriteLine("Missão registrada!");
                break;
            case "2":
                int qtd = repo.ImportarDoRei(@"C:\temp\missoes_reais.csv");
                Console.WriteLine($"{qtd} missões reais importadas com sucesso!");
                break;
            case "3":
                var pendentes = repo.ListarPendentes();
                pendentes.ForEach(Console.WriteLine);
                break;
            case "4":
                Console.Write("Digite o ID da missão concluída: ");
                int id = int.Parse(Console.ReadLine());
                repo.Concluir(id);
                Console.WriteLine("Missão marcada como feita!");
                break;
            case "5":
                int cortadas = repo.CriseRankS();
                Console.WriteLine($"Crise! {cortadas} missões rank S tiveram suas recompensas cortadas!");
                break;
            case "6":
                int deletadas = repo.LimparConcluidas();
                Console.WriteLine($"Quadro limpo! {deletadas} missões removidas.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}