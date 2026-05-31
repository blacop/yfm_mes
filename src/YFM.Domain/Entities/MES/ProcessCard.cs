namespace YFM.Domain.Entities.MES;

/// <summary>流程卡 — 管道/阀门生产追踪单元</summary>
public class ProcessCard : BaseEntity
{
    /// <summary>流程卡号，如 02-2605180012</summary>
    public string CardNo { get; set; } = default!;

    /// <summary>合并单号，如 HB20260518002（可为空）</summary>
    public string? MergeNo { get; set; }

    /// <summary>物料编码</summary>
    public string MaterialCode { get; set; } = default!;

    /// <summary>物料名称</summary>
    public string MaterialName { get; set; } = default!;

    /// <summary>规格型号</summary>
    public string Spec { get; set; } = default!;

    /// <summary>工艺路线，如 CP020508(模压翻边-不锈钢)</summary>
    public string ProcessRoute { get; set; } = default!;

    /// <summary>数量</summary>
    public int Quantity { get; set; }

    /// <summary>打印状态：0=未打印, 1=已打印</summary>
    public int PrintStatus { get; set; }

    /// <summary>是否结卡</summary>
    public bool IsFinished { get; set; }

    /// <summary>车间名称</summary>
    public string Workshop { get; set; } = default!;

    /// <summary>流程卡类型：Pipeline=管道, Valve=阀门</summary>
    public string CardType { get; set; } = default!;

    /// <summary>流程卡日期</summary>
    public DateTime CardDate { get; set; }

    public void Finish()
    {
        if (IsFinished) throw new InvalidOperationException("流程卡已结卡");
        IsFinished = true;
    }

    public void Unfinish()
    {
        if (!IsFinished) throw new InvalidOperationException("流程卡未结卡");
        IsFinished = false;
    }

    public void MarkPrinted() => PrintStatus = 1;
}
