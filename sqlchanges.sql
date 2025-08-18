CREATE NONCLUSTERED INDEX idx_workorders_filtering
ON dbo.WorkOrderTable (IsActive, BranchID, ForCompany, TransferBranch, CreatedOn DESC);