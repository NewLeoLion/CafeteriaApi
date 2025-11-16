using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Models.Response;
using CafeteriaApi.Services;

namespace CafeteriaApi.Mappers;

/// <summary>
/// Classe genérica de mapeamento de entidades para DTOs de resposta.
/// Centraliza toda a lógica de transformação de domínio para API responses.
/// </summary>
public static class EntityToResponseMapper
{
    #region Pedido Mappings

    /// <summary>
    /// Mapeia Pedido para PedidoResponseWithStatus (inclui status do pedido).
    /// </summary>
    public static PedidoResponseWithStatus ToPedidoResponseWithStatus(Pedido pedido)
    {
        return new PedidoResponseWithStatus(
            pedido.Id,
            pedido.ClienteId,
            pedido.EnderecoId,
            pedido.ValorTotal,
            "Aguardando Entrega",
            pedido.Itens.Select(ToItemPedidoResponse)
        );
    }

    /// <summary>
    /// Mapeia Pedido para PedidoResponse (sem status).
    /// </summary>
    public static PedidoResponse ToPedidoResponse(Pedido pedido)
    {
        return new PedidoResponse(
            pedido.Id,
            pedido.ClienteId,
            pedido.EnderecoId,
            pedido.ValorTotal,
            pedido.Itens.Select(ToItemPedidoResponse)
        );
    }

    /// <summary>
    /// Mapeia coleção de Pedidos para PedidoResponseWithStatus.
    /// </summary>
    public static IEnumerable<PedidoResponseWithStatus> ToPedidoResponseWithStatusList(IEnumerable<Pedido> pedidos)
    {
        return pedidos.Select(ToPedidoResponseWithStatus);
    }

    #endregion

    #region ItemPedido Mappings

    /// <summary>
    /// Mapeia ItemPedido para ItemPedidoResponse.
    /// </summary>
    public static ItemPedidoResponse ToItemPedidoResponse(ItemPedido item)
    {
        return new ItemPedidoResponse(
            item.Id,
            item.CafeId,
            item.TamanhoCafeId,
            item.Quantidade,
            item.PrecoUnitario,
            item.Subtotal
        );
    }

    #endregion

    #region Pagamento Mappings

    /// <summary>
    /// Mapeia Pagamento para PagamentoResponse.
    /// Detecta automaticamente o tipo (Pix ou Cartão) e formata os detalhes.
    /// </summary>
    public static PagamentoResponse ToPagamentoResponse(Pagamento pagamento)
    {
        var tipo = pagamento.GetType().Name;
        string? detalhes = null;

        if (pagamento is PagamentoCartao cartao)
            detalhes = $"Cartao:{cartao.Bandeira} ****{cartao.Ultimos4Digitos}";
        else if (pagamento is PagamentoPix pix)
            detalhes = $"Chave:{pix.ChavePix}";

        return new PagamentoResponse(
            pagamento.Id,
            pagamento.Valor,
            pagamento.DataPagamento,
            pagamento.PedidoId,
            tipo,
            detalhes
        );
    }

    #endregion

    #region Cliente Mappings

    /// <summary>
    /// Mapeia Cliente para ClienteResponse.
    /// </summary>
    public static ClienteResponse ToClienteResponse(Cliente cliente)
    {
        return new ClienteResponse(
            cliente.Id,
            cliente.Nome,
            cliente.Email,
            cliente.Cpf,
            cliente.DataNascimento
        );
    }

    /// <summary>
    /// Mapeia coleção de Clientes para ClienteResponse.
    /// </summary>
    public static IEnumerable<ClienteResponse> ToClienteResponseList(IEnumerable<Cliente> clientes)
    {
        return clientes.Select(ToClienteResponse);
    }

    #endregion

    #region Endereco Mappings

    /// <summary>
    /// Mapeia Endereco para EnderecoResponseDetailed.
    /// </summary>
    public static EnderecoResponseDetailed ToEnderecoResponseDetailed(Endereco endereco)
    {
        return new EnderecoResponseDetailed(
            endereco.Id,
            endereco.Rua,
            endereco.Numero,
            endereco.Bairro,
            endereco.Cidade,
            endereco.Estado,
            endereco.Cep,
            endereco.ClienteId
        );
    }

    /// <summary>
    /// Mapeia Endereco para EnderecoResponse.
    /// </summary>
    public static EnderecoResponse ToEnderecoResponse(Endereco endereco)
    {
        return new EnderecoResponse(
            endereco.Id,
            endereco.Rua,
            endereco.Numero,
            endereco.Bairro,
            endereco.Cidade,
            endereco.Estado,
            endereco.Cep,
            endereco.ClienteId
        );
    }

    /// <summary>
    /// Mapeia coleção de Enderecos para EnderecoResponseDetailed.
    /// </summary>
    public static IEnumerable<EnderecoResponseDetailed> ToEnderecoResponseDetailedList(IEnumerable<Endereco> enderecos)
    {
        return enderecos.Select(ToEnderecoResponseDetailed);
    }

    #endregion

    #region Cafe Mappings

    /// <summary>
    /// Mapeia Cafe para CafeResponse (inclui tamanhos).
    /// </summary>
    public static CafeResponse ToCafeResponse(Cafe cafe)
    {
        return new CafeResponse(
            cafe.Id,
            cafe.Nome,
            cafe.Descricao,
            cafe.PrecoBase,
            cafe.ImagemUrl,
            cafe.Tamanhos.Select(ToTamanhoCafeResponse)
        );
    }

    /// <summary>
    /// Mapeia coleção de Cafes para CafeResponse.
    /// </summary>
    public static IEnumerable<CafeResponse> ToCafeResponseList(IEnumerable<Cafe> cafes)
    {
        return cafes.Select(ToCafeResponse);
    }

    #endregion

    #region TamanhoCafe Mappings

    /// <summary>
    /// Mapeia TamanhoCafe para TamanhoCafeResponse.
    /// </summary>
    public static TamanhoCafeResponse ToTamanhoCafeResponse(TamanhoCafe tamanho)
    {
        return new TamanhoCafeResponse(
            tamanho.Id,
            tamanho.Tamanho,
            tamanho.PrecoAdicional
        );
    }

    #endregion

    #region Entrega Mappings

    /// <summary>
    /// Mapeia Entrega para EntregaResponse.
    /// </summary>
    public static EntregaResponse ToEntregaResponse(Entrega entrega)
    {
        return new EntregaResponse(
            entrega.Id,
            entrega.PedidoId,
            entrega.Status,
            entrega.DataAtualizacao
        );
    }

    #endregion

    #region Carrinho Mappings

    /// <summary>
    /// Mapeia ItemCarrinho (in-memory) para CartItemResponse.
    /// </summary>
    public static CartItemResponse ToCartItemResponse(ItemCarrinho item)
    {
        return new CartItemResponse(
            item.Id,
            item.CafeId,
            item.TamanhoCafeId,
            item.Quantidade,
            item.PrecoUnitario
        );
    }

    /// <summary>
    /// Mapeia coleção de ItemCarrinho para CartItemResponse.
    /// </summary>
    public static IEnumerable<CartItemResponse> ToCartItemResponseList(IEnumerable<ItemCarrinho> items)
    {
        return items.Select(ToCartItemResponse);
    }

    #endregion
}
