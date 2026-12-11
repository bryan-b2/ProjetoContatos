using Contatos.Domain.Entites;

namespace Contato.Application.Interfaces
{
    public interface IContatoRepository
    {
        Task<List<Contact>> ListarAsync();

        Task<Contact> BuscarAsync(int id);

        Task<Contact> CriarAsync(Contact contato);

        Task<Contact> AtualizarAsync(int id, Contact contato);

        Task ExcluirAsync(int id);
    }
}