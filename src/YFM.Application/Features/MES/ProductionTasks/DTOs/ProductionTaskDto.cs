namespace YFM.Application.Features.MES.ProductionTasks.DTOs;

public class ProductionTaskDto
{
    public long Id { get; set; }
    public string ProcessCardNo { get; set; } = default!;
    public string TaskStatus { get; set; } = default!;
    public string MaterialName { get; set; } = default!;
    public string Spec { get; set; } = default!;
    public string MaterialCode { get; set; } = default!;
    public DateTime? AssignedAt { get; set; }
    public string Process { get; set; } = default!;
    public string InspectionStatus { get; set; } = default!;
    public string? Department { get; set; }
    public string? Machine { get; set; }
    public int? FinishedQty { get; set; }
}

public class ProductionTaskPageQry
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? StatusFilter { get; set; } // "active"=在产, "finished"=已结束
    public string? ProcessCardNo { get; set; }
    public string? TaskStatus { get; set; }
    public string? MaterialName { get; set; }
    public string? Spec { get; set; }
    public string? MaterialCode { get; set; }
    public string? Process { get; set; }
    public string? InspectionStatus { get; set; }
}
