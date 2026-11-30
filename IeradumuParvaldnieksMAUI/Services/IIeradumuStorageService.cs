using IeradumuParvaldnieksKlases;
using IeradumuParvaldnieksMAUI.Models;
namespace IeradumuParvaldnieksMAUI.Services
{
    public interface IIeradumuStorageService
    {
        Task<List<Ieradums>> IeladetAsync();
        Task SaglabatAsync(IEnumerable<Ieradums> ieradumi);
        Task<List<IeradumuPendingChange>> IeladetPendingChangesAsync();
        Task SaglabatPendingChangesAsync(IEnumerable<IeradumuPendingChange> izmainas);
        Task PievienotPendingChangeAsync(IeradumuPendingChange izmaina);
        Task NonemtPendingChangeAsync(Guid id);
    }
}
