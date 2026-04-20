USE [GTC]
GO

EXEC sp_lock;

SELECT *
    --o.name AS ObjectName,
    --o.type_desc AS ObjectType,
    --s.name AS SchemaName
FROM 
    sys.objects o
JOIN 
    sys.schemas s ON o.schema_id = s.schema_id
WHERE 
    --o.object_id = 1461580245
 --AND
 o.type = 'KEY'



DECLARE @ResourceID NVARCHAR(50);
-- Set your resource ID here
SET @ResourceID = '(dcb268078815)';  -- Example resource ID

-- Get session details for the specified resource
SELECT 
    l.request_session_id AS SessionID,
    l.resource_type AS ResourceType,
    l.resource_associated_entity_id AS ObjectID,
    r.status AS RequestStatus,
    r.command AS Command,
    r.wait_type AS WaitType,
    r.wait_time AS WaitTime,
    r.wait_resource AS WaitResource
FROM 
    sys.dm_tran_locks l
JOIN 
    sys.dm_exec_requests r ON l.request_session_id = r.session_id
WHERE 
    l.resource_type = 'KEY'  -- or 'ROW', based on your use case
    AND CONVERT(NVARCHAR(MAX), l.resource_associated_entity_id) = @ResourceID;  -- Resource ID filter]


--KILL --SPID





