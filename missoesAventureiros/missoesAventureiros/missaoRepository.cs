using Npgsql;
using missoesAventureiros.Models;
using System.IO;

namespace missoesAventureiros.Repositories
{
    public class MissaoRepository
    {
        private string connString =
            "Host = aws-1-sa-east-1.pooler.supabase.com;Port=6543;Database=postgres;Username=postgres.lqduuusgxyeubnjscefh;Password=1234";

        // Opção 1: Inserir  Missao Única
        public void Inserir(Missao m)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            string sql = "INSERT INTO missoes (Titulo, Dificuldade, Recompensa) VALUES (@t, @d, @r)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@t", m.Titulo);
            cmd.Parameters.AddWithValue("@d", m.Dificuldade);
            cmd.Parameters.AddWithValue("@r", m.Recompensa);
            cmd.ExecuteNonQuery();
        }

        // Opção 2: Importar Lote CSV
        public int ImportarDoRei(string caminho)
        {
            if (!File.Exists(caminho)) return 0;
            int contador = 0;
            string[] linhas = File.ReadAllLines(caminho);

            foreach (string linha in linhas)
            {
                if (linha.StartsWith("Titulo")) continue; // Pula cabeçalho
                string[] dados = linha.Split(';');

                var missao = new Missao(dados[0], dados[1], decimal.Parse(dados[2]));
                Inserir(missao);
                contador++;
            }
            return contador;
        }

        // Opção 3: Consultar Pendentes
        public List<Missao> ListarPendentes()
        {
            var lista = new List<Missao>();
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            string sql = "SELECT * FROM Missoes WHERE Concluida = FALSE ORDER BY Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Missao(reader.GetString(1), reader.GetString(2), reader.GetDecimal(3))
                {
                    Id = reader.GetInt32(0),
                    Concluida = reader.GetBoolean(4)
                });
            }
            return lista;
        }

        // Opção 4: Concluir Missão
        public int Concluir(int id)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            string sql = "UPDATE Missoes SET Concluida = TRUE WHERE Id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery();
        }

        // Opção 5: Crise Econômica (Rank S pela metade)
        public int CriseRankS()
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            string sql = "UPDATE Missoes SET Recompensa = Recompensa / 2 WHERE Dificuldade = 'S'";
            using var cmd = new NpgsqlCommand(sql, conn);
            return cmd.ExecuteNonQuery();
        }

        // Opção 6: Limpar Quadro (Deletar Concluídas)
        public int LimparConcluidas()
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            string sql = "DELETE FROM Missoes WHERE Concluida = TRUE";
            using var cmd = new NpgsqlCommand(sql, conn);
            return cmd.ExecuteNonQuery();
        }
    }
}