using System.Threading;
using System.Threading.Tasks;

namespace Kiskovi.Core
{
    public interface IAsyncGameAction : IGameAction
    {
        Task ExecuteAsync(CancellationToken cancellationToken);
    }
}
