USE [GTC]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Create date: <30-10-2024>
-- Description:	<This SP, Updates given orders and inserts a new transaction>
-- =============================================

ALTER PROCEDURE [dbo].[TransactionSP] (
    @semiExecutedOrderID UNIQUEIDENTIFIER,
    @fullyExecutedOrderID UNIQUEIDENTIFIER,

	@semiExecutedOrder_OrderStatus INT,
	@semiExecutedOrder_NotExecutedVolume FLOAT,

	@fullyExecutedOrder_OrderStatus INT,
	@fullyExecutedOrder_NotExecutedVolume FLOAT,

	@fullyExecutedOrder_IsActive BIT,
	@semiExecutedOrder_IsActive BIT,

	@newTransaction_SellOrderID UNIQUEIDENTIFIER,
	@newTransaction_BuyOrderID UNIQUEIDENTIFIER,
	@newTransaction_Price FLOAT,
	@newTransaction_Volume FLOAT,
	@newTransaction_Value FLOAT,
	@newTransaction_TotalCommission FLOAT,


	@sellerUserFinancialID UNIQUEIDENTIFIER,
	@sellerTomanBalance FLOAT,
	@sellerBlockedTomanBalance FLOAT,

	@buyerUserFinancialID UNIQUEIDENTIFIER,
	@buyerTomanBalance FLOAT,
	@buyerBlockedTomanBalance FLOAT,

	@buyerUserPortfolioID UNIQUEIDENTIFIER,
	@buyerUserPortfolioStockID UNIQUEIDENTIFIER,
	@buyerUserPortfolioVolume FLOAT,
	@buyerUserPortfolioBlockedVolume FLOAT,

	@sellerUserPortfolioID UNIQUEIDENTIFIER,
	@sellerUserPortfolioStockID UNIQUEIDENTIFIER,
	@sellerUserPortfolioVolume FLOAT,
	@sellerUserPortfolioBlockedVolume FLOAT
)

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	SET NOCOUNT ON;

	BEGIN TRANSACTION;

	---- Lock the selected orders for updates
	SELECT *
	FROM dbo.[Order] WITH (UPDLOCK, ROWLOCK)
	WHERE [ID] IN (@fullyExecutedOrderID, @semiExecutedOrderID);

	---- Lock the User Financials
	SELECT *
	FROM dbo.UserFinancial WITH (UPDLOCK, ROWLOCK)
	WHERE [ID] IN (@sellerUserFinancialID, @buyerUserFinancialID);

	---- Lock the User Portfolioes
	SELECT *
	FROM dbo.UserPortfolio WITH (UPDLOCK, ROWLOCK)
	WHERE [ID] IN (@sellerUserPortfolioID, @buyerUserPortfolioID);



	-- Update on SemiExecutedOrder
	UPDATE dbo.[Order]
	SET 
		[OrderStatus] = @semiExecutedOrder_OrderStatus,
		[NotExecutedVolume] = @semiExecutedOrder_NotExecutedVolume,
		[IsActive] = @semiExecutedOrder_IsActive,
		[DateUpdate] = CURRENT_TIMESTAMP,
		[ExecutedDate] = CURRENT_TIMESTAMP
	WHERE dbo.[Order].[ID]= @semiExecutedOrderID; --///////////////--
	

	-- Update on fullyExecutedOrder
	UPDATE dbo.[Order]
	SET 
		[OrderStatus] = @fullyExecutedOrder_OrderStatus,
		[NotExecutedVolume] = @fullyExecutedOrder_NotExecutedVolume,
		[IsActive] = @fullyExecutedOrder_IsActive,
		[DateUpdate] = CURRENT_TIMESTAMP,
		[ExecutedDate] = CURRENT_TIMESTAMP
	WHERE dbo.[Order].[ID] = @fullyExecutedOrderID; --///////////////--


	-- Update stock price
	UPDATE dbo.[Stock]
	SET 
		[Price] = dbo.[Order].Price,
		[DateUpdate] = CURRENT_TIMESTAMP
	FROM dbo.[Stock]
	JOIN dbo.[Order] ON [Order].ID = @fullyExecutedOrderID
	WHERE dbo.Stock.[ID] = dbo.[Order].StockID; --///////////////--


	-- Update Seller User Financial
	UPDATE dbo.UserFinancial
	SET 
		[TomanBalance] = @sellerTomanBalance,
		[BlockedTomanBalance] = @sellerBlockedTomanBalance,
		[DateUpdate] = CURRENT_TIMESTAMP
	FROM dbo.UserFinancial
	WHERE ID = @sellerUserFinancialID; --///////////////--

	-- Update Buyer User Financial
	UPDATE dbo.UserFinancial
	SET 
		[TomanBalance] = @buyerTomanBalance,
		[BlockedTomanBalance] = @buyerBlockedTomanBalance,
		[DateUpdate] = CURRENT_TIMESTAMP
	FROM dbo.UserFinancial
	WHERE ID = @buyerUserFinancialID; --///////////////--

	-- Update Buyer User Portfolio
	UPDATE dbo.UserPortfolio
	SET 
		StockID = @buyerUserPortfolioStockID,
		[Volume] = @buyerUserPortfolioVolume,
		BlockedVolume = @buyerUserPortfolioBlockedVolume,
		[DateUpdate] = CURRENT_TIMESTAMP
	FROM dbo.UserPortfolio
	WHERE ID = @buyerUserPortfolioID; --///////////////--

	-- Update Seller User Portfolio
	UPDATE dbo.UserPortfolio
	SET 
		StockID = @sellerUserPortfolioStockID,
		[Volume] = @sellerUserPortfolioVolume,
		BlockedVolume = @sellerUserPortfolioBlockedVolume,
		[DateUpdate] = CURRENT_TIMESTAMP
	FROM dbo.UserPortfolio
	WHERE ID = @sellerUserPortfolioID; --///////////////--

	------------------------------------

	INSERT INTO dbo.[Transaction]
	(
		[ID],
		[SellOrderID],
		[BuyOrderID],
		[Price],
		[Volume],
		[Value],
		[TotalCommission],
		[IsVisible],
		[DateCreate],
		[DateUpdate]
	)
	VALUES
	(
		NEWID(),
		@newTransaction_SellOrderID,
		@newTransaction_BuyOrderID,
		@newTransaction_Price,
		@newTransaction_Volume,
		@newTransaction_Value,
		@newTransaction_TotalCommission,
		1, --[IsVisible]
		CURRENT_TIMESTAMP, --DateCreate,
		NULL -- DateUpdate
	)


	-- Commit the transaction
	COMMIT TRANSACTION;

END
