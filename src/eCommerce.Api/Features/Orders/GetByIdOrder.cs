using Carter;
using Dapper;
using eCommerce.Api.Abstractions.Messaging;
using eCommerce.Api.Database;
using eCommerce.Api.Entities;
using eCommerce.Api.Enums;
using eCommerce.Api.Shared.Bases;

namespace eCommerce.Api.Features.Orders;

public class GetByIdOrder
{
    #region Query
    public sealed class Query : IQuery<Order?>
    {
        public int OrderId { get; set; }
        public Query(int orderId) => OrderId = orderId;
    }
    #endregion

    #region Handler
    internal sealed class Handler(ApplicationDbContext context,
        HandlerExecutor executor) : IQueryHandler<Query, Order?>
    {
        private readonly ApplicationDbContext _context = context;
        private readonly HandlerExecutor _executor = executor;

        public async Task<BaseResponse<Order?>> Handle(Query query, CancellationToken cancellationToken)
        {
            return await _executor.ExecuteAsync(
                query,
                async () => await GetOrderAsync(query.OrderId, cancellationToken),
                cancellationToken
            );
        }

        private async Task<BaseResponse<Order?>> GetOrderAsync(int orderId, CancellationToken cancellationToken)
        {
            var response = new BaseResponse<Order?>();

            const string sqlOrder = @"
                SELECT 
                    o.""OrderId"",
                    o.""OrderDate"",
                    o.""OrderState"",
                    o.""UserId"",
                    o.""Total"",
                    u.""UserId"",
                    u.""Username"",
                    u.""Email"",
                    u.""Firstname"",
                    u.""Lastname"",
                    u.""Address"",
                    u.""Cellphone"",
                    u.""UserType"",
                    u.""CreateDate"" as UserCreateDate,
                    u.""UpdateDate"" as UserUpdateDate
                FROM public.""Orders"" o
                LEFT JOIN public.""Users"" u ON o.""UserId"" = u.""UserId""
                WHERE o.""OrderId"" = @OrderId;";

            const string sqlOrderDetails = @"
                SELECT 
                    od.""OrderDetailId"" as Id,
                    od.""OrderId"",
                    od.""ProductId"",
                    od.""Quantity"",
                    od.""Price""
                FROM public.""OrderDetails"" od
                WHERE od.""OrderId"" = @OrderId;";

            try
            {
                using var connection = _context.CreateConnection();

                // Traer orden con usuario en una sola query
                var order = await connection.QueryAsync<dynamic>(sqlOrder, new { OrderId = orderId });
                var orderRow = order.FirstOrDefault();

                if (orderRow != null)
                {
                    var ord = new Order
                    {
                        OrderId = (int)orderRow.OrderId,
                        OrderDate = (DateTime)orderRow.OrderDate,
                        OrderState = Enum.Parse<OrderState>(orderRow.OrderState.ToString()),
                        Total = (decimal)orderRow.Total,
                        User = orderRow.UserId != null ? new User
                        {
                            UserId = (int)orderRow.UserId,
                            Username = orderRow.Username,
                            Email = orderRow.Email,
                            Firstname = orderRow.Firstname,
                            Lastname = orderRow.Lastname,
                            Address = orderRow.Address,
                            Cellphone = orderRow.Cellphone,
                            UserType = (UserType)orderRow.UserType,
                            CreateDate = (DateTime)orderRow.UserCreateDate,
                            UpdateDate = (DateTime)orderRow.UserUpdateDate
                        } : null
                    };

                    // Traer detalles de la orden
                    var orderDetails = await connection.QueryAsync<OrderDetail>(
                        sqlOrderDetails,
                        new { OrderId = orderId }
                    );
                    ord.OrderDetails = orderDetails.ToList();

                    response.IsSuccess = true;
                    response.Data = ord;
                    response.Message = "Orden obtenida correctamente.";
                }
                else
                {
                    response.IsSuccess = false;
                    response.Data = null;
                    response.Message = "Orden no encontrada.";
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Ocurrió un error al obtener la orden. {ex.Message}";
            }

            return response;
        }
    }
    #endregion

    #region Endpoint
    public class GetByIdOrderEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("api/orders/{id:int}", async (
                IDispatcher dispatcher,
                int id,
                CancellationToken cancellationToken
            ) =>
            {
                var response = await dispatcher.Dispatch<Query, Order?>(new Query(id), cancellationToken);
                return Results.Ok(response);
            });
        }
    }
    #endregion
}
