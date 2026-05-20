using Contra_Filé.Application.DTO;
using Contra_Filé.Application.Repositories;
using Contra_Filé.Domain.Entities;

namespace Contra_Filé.Application.Services;

/// <summary>Orquestra os casos de uso de pedidos.</summary>
public class PedidoService : IPedidoService
{
    private readonly IRepository<Pedido> _repo;

    public PedidoService(IRepository<Pedido> repo) => _repo = repo;

    /// <inheritdoc/>
    public IReadOnlyList<PedidoResponse> GetAll() =>
        _repo.GetAll().Select(PedidoResponse.FromDomain).ToList();

    /// <inheritdoc/>
    public PedidoResponse? GetById(Guid id)
    {
        var pedido = _repo.GetById(id);
        return pedido is null ? null : PedidoResponse.FromDomain(pedido);
    }

    /// <inheritdoc/>
    public PedidoResponse Create(PedidoRequest request)
    {
        var pedido = _repo.Add(request.ToDomain());
        return PedidoResponse.FromDomain(pedido);
    }

    /// <inheritdoc/>
    public bool Delete(Guid id) => _repo.Delete(id);
}