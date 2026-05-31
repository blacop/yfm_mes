namespace YFM.Application.Features.MES.ProcessCards.DTOs;

public class ProcessCardDto
{
    public long Id { get; set; }
    public string CardNo { get; set; } = default!;
    public string? MergeNo { get; set; }
    public string MaterialCode { get; set; } = default!;
    public string MaterialName { get; set; } = default!;
    public string Spec { get; set; } = default!;
    public string ProcessRoute { get; set; } = default!;
    public int Quantity { get; set; }
    public int PrintStatus { get; set; }
    public bool IsFinished { get; set; }
    public string Workshop { get; set; } = default!;
    public string CardType { get; set; } = default!;
    public DateTime CardDate { get; set; }
    public DateTime CreateAt { get; set; }
}

public class ProcessCardPageQry
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string CardType { get; set; } = "Pipeline";
    public string? PrintStatusFilter { get; set; }  // "0"=未打印,"1"=已打印,"finished"=已结卡,"all"=所有
    public string? Workshop { get; set; }
    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
    public string? CardNo { get; set; }
    public string? MergeNo { get; set; }
    public string? MaterialCode { get; set; }
    public string? MaterialName { get; set; }
    public string? Spec { get; set; }
    public string? ProcessRoute { get; set; }
}
