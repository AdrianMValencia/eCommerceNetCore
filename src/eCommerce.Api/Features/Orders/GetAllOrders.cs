using System.Collections.Generic;
using Carter;
using Dapper;
using eCommerce.Api.Abstractions.Messaging;
using eCommerce.Api.Database;
using eCommerce.Api.Entities;
using eCommerce.Api.Enums;
using eCommerce.Api.Shared.Bases;

namespace eCommerce.Api.Features.Orders;

public class GetAllOrders
{
    #region Query
    public sealed class Query : IQuery<IEnumerable<Order>> { }
    #endregion

    #region Handler
    internal sealed class Handler(ApplicationDbContext context,
        HandlerExecutor executor) : IQueryHandler<Query, IEnumerable<Order>>
    {
        private readonly ApplicationDbContext _context = context;
        private readonly HandlerExecutor _executor = executor;

        public async Task<BaseResponse<IEnumerable<Order>>> Handle(Query query, CancellationToken cancellationToken)
        {
            return await _executor.ExecuteAsync(
                query,
                async () => await GetOrdersAsync(cancellationToken),
                cancellationToken
            );
        }

        private async Task<BaseResponse<IEnumerable<Order>>> GetOrdersAsync(CancellationToken cancellationToken)
        {
            var response = new BaseResponse<IEnumerable<Order>>();

            const string sqlOrders = @"
                SELECT 
                    o.""OrderId"",
                    o.""OrderDate"",
                    o.""OrderState"",
                    o.""UserId"",
                    o.""Total""
                FROM public.""Orders"" o
                ORDER BY o.""OrderId"" DESC;";

            const string sqlUsers = @"
                SELECT 
                    u.""UserId"",
                    u.""Username"",
                    u.""Email"",
                    u.""Firstname"",
                    u.""Lastname"",
                    u.""Address"",
                    u.""Cellphone"",
                    u.""UserType"",
                    u.""CreateDate"",
                    u.""UpdateDate""
                FROM public.""Users"" u;";

            const string sqlOrderDetails = @"
                SELECT 
                    od.""OrderDetailId"",
                    od.""OrderId"",
                    od.""ProductId"",
                    od.""Quantity"",
                    od.""Price""
                FROM public.""OrderDetails"" od;";

            try
            {
                using var connection = _context.CreateConnection();

                // Traer todas las órdenes con userId
                var ordersWithUserId = await connection.QueryAsync<dynamic>(sqlOrders);
                var orders = new List<Order>();
                var orderUserIdMap = new Dictionary<int, int>();

                foreach (var row in ordersWithUserId)
                {
                    var order = new Order
                    {
                        OrderId = (int)row.OrderId,
                        OrderDate = (DateTime)row.OrderDate,
                        OrderState = Enum.Parse<OrderState>(row.OrderState.ToString()),
                        Total = (decimal)row.Total,
                        OrderDetails = new List<OrderDetail>()
                    };
                    orders.Add(order);
                    orderUserIdMap.Add(order.OrderId, (int)row.UserId);
                }

                // Traer todos los usuarios
                var users = await connection.QueryAsync<User>(sqlUsers);
                var usersDict = users.ToDictionary(u => u.UserId);

                // Traer todos los detalles de órdenes
                var allOrderDetails = await connection.QueryAsync<OrderDetail>(sqlOrderDetails);
                var detailsDict = allOrderDetails
                    .GroupBy(od => od.OrderId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // Mapear datos a las órdenes
                foreach (var order in orders)
                {
                    int userId = orderUserIdMap[order.OrderId];
                    order.User = usersDict.ContainsKey(userId) ? usersDict[userId] : null;
                    order.OrderDetails = detailsDict.ContainsKey(order.OrderId) ? detailsDict[order.OrderId] : new List<OrderDetail>();
                }

                response.IsSuccess = true;
                response.Data = orders;
                response.Message = "Órdenes obtenidas correctamente.";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Ocurrió un error al obtener las órdenes. {ex.Message}";
            }

            return response;
        }
    }
    #endregion

    #region Endpoint
    public class GetAllOrdersEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("api/orders", async (
                IDispatcher dispatcher,
                CancellationToken cancellationToken
            ) =>
            {
                var response = await dispatcher.Dispatch<Query, IEnumerable<Order>>(new Query(), cancellationToken);
                return Results.Ok(response);
            });
        }
    }
    #endregion
}
