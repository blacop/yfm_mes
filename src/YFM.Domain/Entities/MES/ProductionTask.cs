namespace YFM.Domain.Entities.MES;

/// <summary>生产工序报工记录</summary>
public class ProductionTask : BaseEntity
{
    /// <summary>关联流程卡号</summary>
    public string ProcessCardNo { get; set; } = default!;

    /// <summary>任务状态：待开工 / 生产中 / 已完成</summary>
    public string TaskStatus { get; set; } = "待开工";

    /// <summary>物料名称</summary>
    public string MaterialName { get; set; } = default!;

    /// <summary>规格型号</summary>
    public string Spec { get; set; } = default!;

    /// <summary>物料编码</summary>
    public string MaterialCode { get; set; } = default!;

    /// <summary>派工时间</summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>工序，如 FJ023(钻小眼)</summary>
    public string Process { get; set; } = default!;

    /// <summary>首检状态：待首检 / 首检完成 / 首检不合格</summary>
    public string InspectionStatus { get; set; } = "待首检";

    /// <summary>部门</summary>
    public string? Department { get; set; }

    /// <summary>机台</summary>
    public string? Machine { get; set; }

    /// <summary>完工数量</summary>
    public int? FinishedQty { get; set; }

    public void Start()
    {
        if (TaskStatus == "生产中") throw new InvalidOperationException("任务已在生产中");
        TaskStatus = "生产中";
    }

    public void Complete()
    {
        TaskStatus = "已完成";
    }
}
