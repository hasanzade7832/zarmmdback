using DataAccess;
using DM;
using DM.Models;
using Hubs;
using Services;


namespace NecoWebApiCore.Helper
{
    public static class DependencyInjections
    {
        public static void DInjectionConf(this WebApplicationBuilder builder, Action<AppSetting> configure)
        {
            //Services
            //builder.Services.AddScoped<IProgramFieldService, ProgramFieldService>();
            builder.Services.AddScoped<CryptoService, CryptoService>();
            builder.Services.AddScoped<JwtService, JwtService>();
            builder.Services.AddScoped<TokenManagerService, TokenManagerService>();
            builder.Services.AddScoped<AuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<UserFinancialService, UserFinancialService>();
            builder.Services.AddScoped<TransactionService, TransactionService>();
            builder.Services.AddScoped<UserCardService, UserCardService>();
            builder.Services.AddScoped<OrderService, OrderService>();
            builder.Services.AddScoped<UserPortfolioService, UserPortfolioService>();
            builder.Services.AddScoped<StockService, StockService>();
            builder.Services.AddSingleton<HubConnectionMapperService, HubConnectionMapperService>();
            builder.Services.AddScoped<AppSettingService, AppSettingService>();
            builder.Services.AddScoped<AdminService, AdminService>();
            builder.Services.AddScoped<MoneyTransactionService, MoneyTransactionService>();
            builder.Services.AddScoped<UserService, UserService>();
            builder.Services.AddScoped<TicketService, TicketService>();
            builder.Services.AddScoped<TicketMessageService, TicketMessageService>();
            builder.Services.AddScoped<StoreService, StoreService>();
            builder.Services.AddScoped<StockPriceSourceService, StockPriceSourceService>();
            builder.Services.AddScoped<GroupService, GroupService>();


            builder.Services.AddScoped<HubsService<TradeHub>, HubsService<TradeHub>>();
            builder.Services.AddScoped<HubsService<TicketsHub>, HubsService<TicketsHub>>();
            builder.Services.AddScoped<HubsService<StoreHub>, HubsService<StoreHub>>();





            //Repositories
            //builder.Services.AddScoped<IRepository<nAccessGroup>, Repository<nAccessGroup>>();

            builder.Services.AddScoped<IRepository<User>, Repository<User>>();
            builder.Services.AddScoped<IRepository<UserCard>, Repository<UserCard>>();
            builder.Services.AddScoped<IRepository<UserFinancial>, Repository<UserFinancial>>();
            builder.Services.AddScoped<IRepository<MoneyTransaction>, Repository<MoneyTransaction>>();
            builder.Services.AddScoped<IRepository<Transaction>, Repository<Transaction>>();
            builder.Services.AddScoped<IRepository<Order>, Repository<Order>>();
            builder.Services.AddScoped<IRepository<Stock>, Repository<Stock>>();
            builder.Services.AddScoped<IRepository<UserPortfolio>, Repository<UserPortfolio>>();
            builder.Services.AddScoped<IRepository<AppSetting>, Repository<AppSetting>>();
            builder.Services.AddScoped<IRepository<Ticket>, Repository<Ticket>>();
            builder.Services.AddScoped<IRepository<TicketMessage>, Repository<TicketMessage>>();
            builder.Services.AddScoped<IRepository<Store>, Repository<Store>>();
            builder.Services.AddScoped<IRepository<Group>, Repository<Group>>();
            builder.Services.AddScoped<IRepository<StockPriceSource>, Repository<StockPriceSource>>();





            //DBContexts
            builder.Services.AddScoped<GTCDbContext, GTCDbContext>();
            //var connectionString = builder.Configuration.GetConnectionString("AppDB");
            //builder.Services.AddScoped<NecoDBContext>(provider => new NecoDBContext(connectionString));


            /// <summary>
            /// report : below for DI for report subPorgram
            /// </summary>
            //var connectionStringExtendedDB = builder.Configuration
            //    .GetSection("ConnectionString").GetSection("MSQL").GetSection("LogDB").Value;

            //builder.Services.AddScoped<ReportDBContext>(provider => new ReportDBContext(connectionStringExtendedDB));
            //builder.Services.AddDbContext<ReportDBContext>(options => options.UseSqlServer(connectionStringExtendedDB));

            //Set Configuration
            builder.Services.Configure(configure);
        }
    }
}
