namespace DotnetHotel.Application.Modules.Reception;

public interface IReceptionService
{
    Task<IReadOnlyList<ReceptionSituationDto>> ListSituationsAsync(CancellationToken cancellationToken);
}
