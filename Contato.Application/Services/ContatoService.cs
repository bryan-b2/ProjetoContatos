using Contato.Application.Interfaces;
using Contatos.Domain.Entites;

namespace Contato.Application.Services
{
    public class ContatoService
    {
        private readonly IContatoRepository _repository;

        public ContatoService(IContatoRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Contact>> ListarAsync()
        {
            return _repository.ListarAsync();
        }

        public IContatoRepository Get_repository1()
        {
            return _repository;
        }

        public Task<Contact?> BuscarAsync(int id, IContatoRepository _repository1)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido.");

            return _repository1.BuscarAsync(id);
        }

        public Task CriarAsync(Contact contato)
        {
            if (contato == null)
                throw new ArgumentNullException(nameof(contato));

            if (string.IsNullOrWhiteSpace(contato.Nome))
                throw new ArgumentException("O nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(contato.Telefone))
                throw new ArgumentException("O telefone é obrigatório.");

            return _repository.CriarAsync(contato);
        }

        public Task AtualizarAsync(int value, Contact contato)
        {
            if (contato == null)
                throw new ArgumentNullException(nameof(contato));

            if (contato.Id <= 0)
                throw new ArgumentException("ID inválido.");

            if (string.IsNullOrWhiteSpace(contato.Nome))
                throw new ArgumentException("O nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(contato.Telefone))
                throw new ArgumentException("O telefone é obrigatório.");

            return _repository.AtualizarAsync(contato.Id, contato);
        }

        public Task ExcluirAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido.");

            return _repository.ExcluirAsync(id);
        }
    }
}
