using AgendaApi.Domain;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using static AgendaApi.DTOs.ContatoDtos;

namespace AgendaApi.Repositories
{
    public class ContatoRepository(IConfiguration configuration) : IContatoRepository
    {
        private IDbConnection CreateConnection()
        => new SqlConnection(configuration.GetConnectionString("DefaultConnection"));

        public async Task<Contato> CriarAsync(CriarContatoRequest request)
        {
            const string sql = """
            INSERT INTO Contatos (Nome, Telefone, Email)
            OUTPUT INSERTED.Id, INSERTED.Nome, INSERTED.Telefone, INSERTED.Email, INSERTED.DataCriacao, INSERTED.DataAtualizacao
            VALUES (@Nome, @Telefone, @Email);
            """;

            using var conn = CreateConnection();
            return await conn.QuerySingleAsync<Contato>(sql, request);
        }

        public async Task<IEnumerable<Contato>> BuscarAsync(int? id, string? nome, string? email, string? telefone)
        {
            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            if (id.HasValue)
            {
                conditions.Add("Id = @Id");
                parameters.Add("Id", id.Value);
            }
            if (!string.IsNullOrWhiteSpace(nome))
            {
                conditions.Add("Nome LIKE @Nome");
                parameters.Add("Nome", $"%{nome}%");
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                conditions.Add("Email = @Email");
                parameters.Add("Email", email);
            }
            if (!string.IsNullOrWhiteSpace(telefone))
            {
                conditions.Add("Telefone = @Telefone");
                parameters.Add("Telefone", telefone);
            }

            var whereClause = conditions.Count > 0
                ? "WHERE " + string.Join(" AND ", conditions)
                : string.Empty;

            var sql = $"SELECT Id, Nome, Telefone, Email, DataCriacao, DataAtualizacao FROM Contatos {whereClause} ORDER BY Nome;";

            using var conn = CreateConnection();
            return await conn.QueryAsync<Contato>(sql, parameters);
        }

        public async Task<PagedResponse<Contato>> ListarPaginadoAsync(int page, int pageSize)
        {
            const string sql = """
            SELECT COUNT(1) FROM Contatos;

            SELECT Id, Nome, Telefone, Email, DataCriacao, DataAtualizacao
            FROM Contatos
            ORDER BY Id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

            var offset = (page - 1) * pageSize;

            using var conn = CreateConnection();
            using var multi = await conn.QueryMultipleAsync(sql, new { Offset = offset, PageSize = pageSize });

            var totalRecords = await multi.ReadSingleAsync<int>();
            var items = await multi.ReadAsync<Contato>();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            return new PagedResponse<Contato>(items, page, pageSize, totalRecords, totalPages);
        }

        public async Task<bool> AtualizarCompletoAsync(int id, string telefoneAtual, string emailAtual, AtualizarContatoPutRequest request)
        {
            const string sql = """
            UPDATE Contatos
            SET Nome = @Nome,
                Telefone = @NovoTelefone,
                Email = @NovoEmail,
                DataAtualizacao = SYSUTCDATETIME()
            WHERE Id = @Id AND Telefone = @TelefoneAtual AND Email = @EmailAtual;
            """;

            using var conn = CreateConnection();
            var affected = await conn.ExecuteAsync(sql, new
            {
                Id = id,
                TelefoneAtual = telefoneAtual,
                EmailAtual = emailAtual,
                request.Nome,
                NovoTelefone = request.Telefone,
                NovoEmail = request.Email
            });

            return affected > 0;
        }

        public async Task<bool> AtualizarParcialAsync(int id, string telefoneAtual, string emailAtual, AtualizarContatoPatchRequest request)
        {
            var updates = new List<string> { "DataAtualizacao = SYSUTCDATETIME()" };
            var parameters = new DynamicParameters();

            parameters.Add("Id", id);
            parameters.Add("TelefoneAtual", telefoneAtual);
            parameters.Add("EmailAtual", emailAtual);

            if (!string.IsNullOrWhiteSpace(request.Nome))
            {
                updates.Add("Nome = @Nome");
                parameters.Add("Nome", request.Nome);
            }
            if (!string.IsNullOrWhiteSpace(request.Telefone))
            {
                updates.Add("Telefone = @NovoTelefone");
                parameters.Add("NovoTelefone", request.Telefone);
            }
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                updates.Add("Email = @NovoEmail");
                parameters.Add("NovoEmail", request.Email);
            }

            // Se nenhum campo válido foi enviado além da data
            if (updates.Count == 1) return false;

            var sql = $"""
            UPDATE Contatos
            SET {string.Join(", ", updates)}
            WHERE Id = @Id AND Telefone = @TelefoneAtual AND Email = @EmailAtual;
            """;

            using var conn = CreateConnection();
            var affected = await conn.ExecuteAsync(sql, parameters);
            return affected > 0;
        }

        public async Task<int> DeletarAsync(int? id, string? telefone, string? email)
        {
            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            if (id.HasValue)
            {
                conditions.Add("Id = @Id");
                parameters.Add("Id", id.Value);
            }
            if (!string.IsNullOrWhiteSpace(telefone))
            {
                conditions.Add("Telefone = @Telefone");
                parameters.Add("Telefone", telefone);
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                conditions.Add("Email = @Email");
                parameters.Add("Email", email);
            }

            // Trava de segurança: nunca executar DELETE sem cláusula WHERE
            if (conditions.Count == 0)
                throw new ArgumentException("Informe ao menos um parâmetro (id, telefone ou email) para exclusão.");

            var sql = $"DELETE FROM Contatos WHERE {string.Join(" AND ", conditions)};";

            using var conn = CreateConnection();
            return await conn.ExecuteAsync(sql, parameters);
        }
    }
}
