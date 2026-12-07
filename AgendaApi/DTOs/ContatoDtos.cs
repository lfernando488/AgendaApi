namespace AgendaApi.DTOs
{
    public class ContatoDtos
    {
        public record CriarContatoRequest(string Nome, string Telefone, string Email);

        public record AtualizarContatoPutRequest(string Nome, string Telefone, string Email);

        public record AtualizarContatoPatchRequest(string? Nome, string? Telefone, string? Email);

        public record PagedResponse<T>(IEnumerable<T> Data, int Page, int PageSize, int TotalRecords, int TotalPages);
    }
}
