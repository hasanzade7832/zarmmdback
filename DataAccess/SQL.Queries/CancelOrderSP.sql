USE [GTC]
GO
/****** Object:  StoredProcedure [dbo].[OrderSP]    Script Date: 2024-11-06 11:47:12 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[CancelOrderSP] (
	@orderID UNIQUEIDENTIFIER,
	@orderStatus INT,
	@orderIsActive BIT,

	@userFinancialID UNIQUEIDENTIFIER,
	@userPortfolioID UNIQUEIDENTIFIER,

	@userFinancialTomanBalance FLOAT,
	@userFinancialBlockedTomanBalance FLOAT,

	@userPortfolioVolume FLOAT,
	@userPortfolioBlockedVolume FLOAT
)

AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRANSACTION;

		-- Lock the selected order
		SELECT *
		FROM dbo.[Order] WITH (XLOCK, ROWLOCK)
		WHERE [ID] = @orderID;


		-- Lock the selected user Financial
		SELECT *
		FROM dbo.UserFinancial WITH (XLOCK, ROWLOCK)
		WHERE [ID] = @userFinancialID;

		-- Lock the selected user Portfolio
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
			[Volume] = @userPortfolioVolume,
			[BlockedVolume] = @userPortfolioBlockedVolume,
			[DateUpdate] = CURRENT_TIMESTAMP
		WHERE [ID] = @userPortfolioID;


		-- Update selected order
		UPDATE dbo.[Order]
		SET 
			OrderStatus = @orderStatus, --Canceled
			IsActive = @orderIsActive,
			DateUpdate = CURRENT_TIMESTAMP
		WHERE ID = @orderID;

		-- Commit the transaction
		COMMIT TRANSACTION;

END
