USE [GTC]
GO
/****** Object:  StoredProcedure [dbo].[OrderSP]    Script Date: 1/10/2025 1:38:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[OrderSP] (
	@userFinancialID UNIQUEIDENTIFIER,
    @userPortfolioID UNIQUEIDENTIFIER,

	@userFinancialTomanBalance FLOAT,
	@userFinancialBlockedTomanBalance FLOAT,

	@userPortfolioStockID UNIQUEIDENTIFIER,
	@userPortfolioVolume FLOAT,
	@userPortfolioBlockedVolume FLOAT,
	
	
	@orderID UNIQUEIDENTIFIER,            
	@orderSide INT,            
	@orderStatus INT,           
	@orderStockID UNIQUEIDENTIFIER, 
	@orderVolume FLOAT ,           
	@orderNotExecutedVolume FLOAT,
	@orderPrice FLOAT, 
	@orderValue FLOAT, 
	@orderIsActive BIT, 
	@orderCommissionToman FLOAT,  
	@orderUserID UNIQUEIDENTIFIER,
	@orderIsEasyTrade BIT
)

AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRANSACTION;

		----- Locks ------

		-- Lock the selected userFinancial
		SELECT *
		FROM dbo.UserFinancial WITH (XLOCK, ROWLOCK)
		WHERE [ID] = @userFinancialID;

		-- Lock the selected userPortfolio
		SELECT *
		FROM dbo.UserPortfolio WITH (XLOCK, ROWLOCK)
		WHERE [ID] = @userPortfolioID;

		-- Update User Financial
		UPDATE dbo.UserFinancial
		SET 
			[TomanBalance] = @userFinancialTomanBalance,
			[BlockedTomanBalance] = @userFinancialBlockedTomanBalance,
			[DateUpdate] = CURRENT_TIMESTAMP
		WHERE ID = @userFinancialID;

		-- Update User Portfolio
		UPDATE dbo.UserPortfolio
		SET 
			[StockID] = @userPortfolioStockID,
			[Volume] = @userPortfolioVolume,
			[BlockedVolume] = @userPortfolioBlockedVolume,
			[DateUpdate] = CURRENT_TIMESTAMP
		WHERE [ID] = @userPortfolioID;

		-- Insert new order and capture ID
		DECLARE @InsertedOrders TABLE (InsertedID UNIQUEIDENTIFIER);
		INSERT INTO dbo.[Order]
		(
			[ID], 
			[OrderSide],
			[OrderStatus],
			[StockID],
			[Volume],
			[NotExecutedVolume],
			[Price],
			[Value],
			[IsActive],
			[ExecutedDate],
			[CommissionToman],
			[UserID],
			[IsVisible],
			[DateCreate],
			[DateUpdate],
			[IsEasyTrade]
		)
		OUTPUT INSERTED.ID INTO @InsertedOrders
		VALUES
		(  
			@orderID,
			@orderSide,            
			@orderStatus,           
			@orderStockID,          
			@orderVolume,           
			@orderNotExecutedVolume,
			@orderPrice,
			@orderValue,
			@orderIsActive, 
			NULL,
			@orderCommissionToman,
			@orderUserID, 
			1, --[IsVisible]
			CURRENT_TIMESTAMP, -- DateCreate
			NULL, -- DateUpdate
			@orderIsEasyTrade
		);

		-- Commit the transaction
		COMMIT TRANSACTION;

		-- Return the inserted order after commit
		SELECT 
			ID,
            OrderSide,
            OrderStatus,
            StockID,
            Volume,
            NotExecutedVolume,
            Price,
            Value,
            IsActive,
            ExecutedDate,
            CommissionToman,
            UserID,
            IsVisible,
            DateCreate,
            DateUpdate,
			IsEasyTrade
		FROM [Order] WHERE ID = (SELECT InsertedID FROM @InsertedOrders);

END
