using AgendaApi.Domain;
using static AgendaApi.DTOs.ContatoDtos;

namespace AgendaApi.Repositories
{
    public interface IContatoRepository
    {
        Task<Contato> CriarAsync(CriarContatoRequest request);
        Task<IEnumerable<Contato>> BuscarAsync(int? id, string? nome, string? email, string? telefone);
        Task<PagedResponse<Contato>> ListarPaginadoAsync(int page, int pageSize);
        Task<bool> AtualizarCompletoAsync(int id, string telefoneAtual, string emailAtual, AtualizarContatoPutRequest request);
        Task<bool> AtualizarParcialAsync(int id, string telefoneAtual, string emailAtual, AtualizarContatoPatchRequest request);
        Task<int> DeletarAsync(int? id, string? telefone, string? email);
    }
}
