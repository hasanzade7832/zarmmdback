USE [GTC]
GO
 
DECLARE 
    @semiExecutedOrderID UNIQUEIDENTIFIER,
    @fullyExecutedOrderID UNIQUEIDENTIFIER,

	@semiExecutedOrder_OrderStatus INT,
	@semiExecutedOrder_NotExecutedVolume FLOAT,

	@fullyExecutedOrder_OrderStatus INT,
	@fullyExecutedOrder_NotExecutedVolume FLOAT,
	@fullyExecutedOrder_IsActive BIT,

	@newTransaction_ID UNIQUEIDENTIFIER,
	@newTransaction_SellOrderID UNIQUEIDENTIFIER,
	@newTransaction_BuyOrderID UNIQUEIDENTIFIER,
	@newTransaction_Price FLOAT,
	@newTransaction_Volume FLOAT,
	@newTransaction_Value FLOAT,
	@newTransaction_TotalCommission FLOAT


SET @fullyExecutedOrderID = 'D5540FE6-C667-4241-6936-08DCF81E637C';
SET @semiExecutedOrderID = '004CB142-F183-4CFF-6935-08DCF81E637C';


BEGIN TRANSACTION;

---- Lock the selected orders for updates
SELECT *
FROM dbo.[Order] WITH (UPDLOCK, ROWLOCK)
WHERE [ID] IN (@fullyExecutedOrderID, @semiExecutedOrderID);



-- Update on SemiExecutedOrder
UPDATE dbo.[Order]
SET 
	[OrderStatus] = @semiExecutedOrder_OrderStatus,
	[NotExecutedVolume] = @semiExecutedOrder_NotExecutedVolume,
	[DateUpdate] = CURRENT_TIMESTAMP
WHERE dbo.[Order].[ID]= @semiExecutedOrderID; --///////////////--
	

-- Update on fullyExecutedOrder
UPDATE dbo.[Order]
SET 
	[OrderStatus] = @fullyExecutedOrder_OrderStatus,
	[NotExecutedVolume] = @fullyExecutedOrder_NotExecutedVolume,
	[IsActive] = @fullyExecutedOrder_IsActive,
	[DateUpdate] = CURRENT_TIMESTAMP
WHERE dbo.[Order].[ID] = @fullyExecutedOrderID; --///////////////--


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
	@newTransaction_ID,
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
