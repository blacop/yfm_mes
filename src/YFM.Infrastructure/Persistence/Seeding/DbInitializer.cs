using Microsoft.EntityFrameworkCore;
using YFM.Domain.Entities.Commerce;
using YFM.Domain.Entities.MES;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Enums;

namespace YFM.Infrastructure.Persistence.Seeding;

/// <summary>开发环境种子数据，只在数据库为空时执行</summary>
public static class DbInitializer
{
    private const string DefaultTenant = "100.02";
    private const string DefaultOrgCode = "100.02";
    private const string DefaultOrgName = "有氟密管阀集团有限公司";
    private const string SeedUser = "system";

    public static async Task SeedAsync(AppDbContext ctx)
    {
        await ctx.Database.MigrateAsync();

        var now = DateTime.UtcNow;

        if (!await ctx.Departments.IgnoreQueryFilters().AnyAsync())
        {

        Department D(string code, string name, string? altName = null,
                      long? parentId = null, bool isLeaf = true, int sort = 0,
                      AuditStatus status = AuditStatus.Active)
            => new()
            {
                TenantCode = DefaultTenant,
                OrgCode = DefaultOrgCode,
                OrgName = DefaultOrgName,
                Code = code,
                Name = name,
                AltName = altName,
                ParentId = parentId,
                IsLeaf = isLeaf,
                SortOrder = sort,
                Status = status,
                CreateAt = now, CreateBy = SeedUser, CreateName = "系统",
                UpdateAt = now, UpdateBy = SeedUser, UpdateName = "系统",
            };

        var departments = new List<Department>
        {
            D("BM000020", "财务部",     sort: 10),
            D("BM000022", "仓储部",     isLeaf: false, sort: 20),
            D("BM000028", "人事行政部",  sort: 30),
            D("BM000029", "福建后勤部",  sort: 40),
            D("BM000030", "福建阀门包装车间", sort: 50),
            D("BM000032", "福建管道包装车间", sort: 60),
            D("BM000034", "福建管道车间",   sort: 70),
            D("BM000035", "福建补偿器车间", sort: 80),
            D("BM000037", "福建等静压车间", sort: 90),
            D("BM000019", "温州本部包装车间", sort: 100),
            D("BM000021", "采购部",     sort: 110),
            D("BM000024", "外贸部",     sort: 120),
            D("BM000025", "销售部",     sort: 130),
            D("BM000026", "信息部",     sort: 140),
            D("BM000055", "阀包车间",   sort: 150),
            D("BM000062", "行政部",     sort: 160),
            D("BM000067", "管理中心",   sort: 170),
            D("BM000023", "总经办",     sort: 180),
            // 已停用
            D("BM000031", "温州本部数控小组", status: AuditStatus.Inactive, sort: 200),
            D("BM000033", "温州本部打磨小组", status: AuditStatus.Inactive, sort: 210),
            D("BM000036", "温州本部维保小组", status: AuditStatus.Inactive, sort: 220),
            D("BM000038", "温州本部电焊小组", status: AuditStatus.Inactive, sort: 230),
            D("BM000040", "温州本部装配车间", status: AuditStatus.Inactive, sort: 240),
            D("BM000041", "温州本部金工车间", status: AuditStatus.Inactive, sort: 250),
            D("BM000042", "温州本部计划部",   status: AuditStatus.Inactive, sort: 260),
            D("BM000043", "温州本部衬里车间", status: AuditStatus.Inactive, sort: 270),
        };

            await ctx.Departments.AddRangeAsync(departments);
            await ctx.SaveChangesAsync();
        }

        // ── 客户种子数据 ──────────────────────────────────
        if (!await ctx.Customers.IgnoreQueryFilters().AnyAsync())
        {
            Customer C(string code, string name, string orgCode = DefaultOrgCode,
                       string orgName = DefaultOrgName, AuditStatus status = AuditStatus.Active)
                => new()
                {
                    TenantCode = DefaultTenant, OrgCode = orgCode, OrgName = orgName,
                    Code = code, Name = name, Status = status,
                    CreateAt = now, CreateBy = SeedUser, CreateName = "admin",
                    UpdateAt = now, UpdateBy = SeedUser, UpdateName = "admin",
                };

            var customers = new List<Customer>
            {
                C("CUST000003", "浙江天宇药业股份有限公司"),
                C("100.01", "浙江有氟密阀门有限公司"),
                C("100.02", "有氟密管阀集团有限公司"),
                C("100.04", "年高"),
                C("100.05", "工匠"),
                C("100.06", "晨日"),
                C("100.07", "健雄"),
                C("100.08", "匠工"),
                C("000", "销售客户"),
                C("GN.1.001.1.001", "卓开全"),
                C("CUST000001", "温州巧工阀门有限公司"),
                C("CUST000002", "双锐（天津）阀门有限公司"),
                C("CUST000004", "福鼎健雄防腐科技有限公司"),
                C("CUST000005", "温州工匠陶瓷阀有限公司"),
                C("CUST000006", "福建晨日科技有限公司"),
            };
            await ctx.Customers.AddRangeAsync(customers);
            await ctx.SaveChangesAsync();
        }

        // ── 供应商种子数据 ────────────────────────────────
        if (!await ctx.Suppliers.IgnoreQueryFilters().AnyAsync())
        {
            Supplier S(string code, string name, AuditStatus status = AuditStatus.Active,
                       DateTime? auditedAt = null)
                => new()
                {
                    TenantCode = DefaultTenant, Code = code, Name = name, Status = status,
                    AuditedAt = status == AuditStatus.Active ? (auditedAt ?? now) : null,
                    CreateAt = now, CreateBy = SeedUser, CreateName = "admin",
                    UpdateAt = now, UpdateBy = SeedUser, UpdateName = "admin",
                };

            var suppliers = new List<Supplier>
            {
                S("100.01", "浙江有氟密阀门有限公司"),
                S("100.02", "有氟密管阀集团有限公司"),
                S("100.03", "滨海园区"),
                S("VEN00022", "双锐（天津）阀门有限公司"),
                S("VEN00024", "温州巧工阀门有限公司"),
                S("100.04", "温州年高国际贸易有限公司"),
                S("100.05", "温州工匠陶瓷阀有限公司"),
                S("100.06", "福建晨日科技有限公司"),
                S("100.07", "福鼎健雄防腐科技有限公司"),
                S("100.08", "福鼎匠工智能控制阀有限公司"),
            };
            await ctx.Suppliers.AddRangeAsync(suppliers);
            await ctx.SaveChangesAsync();
        }

        // ── 流程卡种子 ──────────────────────────────────
        if (!await ctx.ProcessCards.IgnoreQueryFilters().AnyAsync())
        {
            var mesNow = DateTime.UtcNow;
            ProcessCard PC(string cardNo, string? mergeNo, string matCode, string matName,
                string spec, string route, int qty, int printStatus, string workshop, string type, DateTime date) => new()
            {
                CardNo = cardNo, MergeNo = mergeNo, MaterialCode = matCode, MaterialName = matName,
                Spec = spec, ProcessRoute = route, Quantity = qty, PrintStatus = printStatus,
                IsFinished = false, Workshop = workshop, CardType = type, CardDate = date,
                TenantCode = DefaultTenant, CreateAt = mesNow, CreateBy = SeedUser,
                CreateName = "系统", UpdateAt = mesNow, UpdateBy = SeedUser, UpdateName = "系统",
            };

            var pipelineCards = new List<ProcessCard>
            {
                PC("02-2605180012","HB20260518002","71830041082110080600001","衬氟同心异径管(准成品)","TYJDJY 10C-DN80xDN50","CP020508(模压翻边-不锈钢)",10,0,"福建管件车间","Pipeline",new DateTime(2026,5,18)),
                PC("02-2605180011","HB20260518002","71830041082106060500001","衬氟同心异径管(准成品)","TYJDJY 10C-DN50xDN40","CP020508(模压翻边-不锈钢)",10,0,"福建管件车间","Pipeline",new DateTime(2026,5,18)),
                PC("02-2605180010",null,"71230041082105050000004","90度衬氟弯头(准成品)","WTDJY 10C-DN40","CP020508(模压翻边-不锈钢)",20,0,"福建管道车间","Pipeline",new DateTime(2026,5,18)),
                PC("02-2605180006","HB20260518001","71230041082106060000004","90度衬氟弯头(准成品)","WTDJY 10C-DN50","CP020508(模压翻边-不锈钢)",20,0,"福建管道车间","Pipeline",new DateTime(2026,5,18)),
                PC("02-2605180005","HB20260518001","71230041082110080000004","90度衬氟弯头(准成品)","WTDJY 10C-DN80","CP020508(模压翻边-不锈钢)",15,0,"福建管道车间","Pipeline",new DateTime(2026,5,18)),
                PC("02-2605180004","HB20260518001","71230041082108070000004","90度衬氟弯头(准成品)","WTDJY 10C-DN65","CP020508(模压翻边-不锈钢)",15,0,"福建管道车间","Pipeline",new DateTime(2026,5,18)),
                PC("02-2605140003","HB20260514002","75540041082000050000003","二型短接(准成品)","DJDJY 16C-DN40","CP020508(模压翻边-不锈钢)",30,0,"福建管道车间","Pipeline",new DateTime(2026,5,14)),
                PC("02-2605140002","HB20260514002","75541080000000050000001","一型短接(准成品)","DJ 16-DN40(φ85xφ40)","CP020508(模压翻边-不锈钢)",30,0,"福建管道车间","Pipeline",new DateTime(2026,5,14)),
                PC("02-2605140001","HB20260514001","75540041082000060000003","三型短接(准成品)","DJDJY 16C-DN50","CP020508(模压翻边-不锈钢)",25,0,"福建管道车间","Pipeline",new DateTime(2026,5,14)),
                PC("02-2605130005","HB20260513003","71230041082112090000004","90度衬氟弯头(准成品)","WTDJY 10C-DN100","CP020508(模压翻边-不锈钢)",15,0,"福建管道电焊车间","Pipeline",new DateTime(2026,5,13)),
                PC("02-2605130004","HB20260513002","71230041082115120000004","90度衬氟弯头(准成品)","WTDJY 10C-DN125","CP020508(模压翻边-不锈钢)",10,0,"福建管道电焊车间","Pipeline",new DateTime(2026,5,13)),
                PC("02-2605130003","HB20260513002","71230041082115120000003","45度衬氟弯头(准成品)","WTDJY 10C-DN125","CP020508(模压翻边-不锈钢)",10,0,"福建管道电焊车间","Pipeline",new DateTime(2026,5,13)),
                PC("02-2605130002","HB20260513001","71230041082115120000002","衬氟三通(准成品)","TDJY 10C-DN125","CP020508(模压翻边-不锈钢)",8,0,"福建管道电焊车间","Pipeline",new DateTime(2026,5,13)),
                PC("02-2605130001","HB20260513001","71230041082112090000002","衬氟三通(准成品)","TDJY 10C-DN100","CP020508(模压翻边-不锈钢)",12,0,"福建管道电焊车间","Pipeline",new DateTime(2026,5,13)),
                PC("02-2605120008","HB20260512004","71830041082112090600001","衬氟同心异径管(准成品)","TYJDJY 10C-DN100xDN80","CP020508(模压翻边-不锈钢)",8,0,"福建管件车间","Pipeline",new DateTime(2026,5,12)),
                PC("02-2605120007","HB20260512003","71830041082112090500001","衬氟偏心异径管(准成品)","PXJDJY 10C-DN100xDN80","CP020508(模压翻边-不锈钢)",8,1,"福建管件车间","Pipeline",new DateTime(2026,5,12)),
                PC("02-2605120006","HB20260512003","71830041082110080500001","衬氟偏心异径管(准成品)","PXJDJY 10C-DN80xDN65","CP020508(模压翻边-不锈钢)",10,1,"福建管件车间","Pipeline",new DateTime(2026,5,12)),
                PC("02-2605120005","HB20260512002","71830041082108070500001","衬氟偏心异径管(准成品)","PXJDJY 10C-DN65xDN50","CP020508(模压翻边-不锈钢)",12,1,"福建管件包装车间","Pipeline",new DateTime(2026,5,12)),
                PC("02-2605120004","HB20260512002","71830041082106060500001","衬氟偏心异径管(准成品)","PXJDJY 10C-DN50xDN40","CP020508(模压翻边-不锈钢)",15,1,"福建管件包装车间","Pipeline",new DateTime(2026,5,12)),
                PC("02-2605120003","HB20260512001","73140041082106060000002","衬氟蝶阀管(准成品)","CFJG 10C-DN50","CP020508(模压翻边-不锈钢)",20,1,"福建管道包装车间","Pipeline",new DateTime(2026,5,12)),
            };

            var valveCards = new List<ProcessCard>
            {
                PC("02-202604210001",null,"31101171061090005500001","衬氟球阀阀体(衬里完)","Q41F46-150LBR-1 1/2\"","Q01010301(球阀球25-40)",5,0,"福建阀门衬里车间","Valve",new DateTime(2026,4,21)),
                PC("02-202604170001","HB20260511001","31102171061090005500001","衬氟球阀阀盖(衬里完)","Q41F46-150LBR-1 1/2\"","Q01010102(球阀体挤压25-200)",5,0,"福建阀门衬里车间","Valve",new DateTime(2026,4,17)),
                PC("02-202604080003",null,"21115059109000000109209000001","衬氟球阀(准成品)","Q41F46-25C-DN100","Q01010201(球阀盖注塑25-50)",3,0,"福建阀门装配车间","Valve",new DateTime(2026,4,8)),
                PC("02-202604080002",null,"47101170590000005900001","衬里隔膜阀阀体(金工完)","G41-150LBC-4\"","Q01010201(球阀盖注塑25-50)",3,0,"福建阀门金工车间","Valve",new DateTime(2026,4,8)),
                PC("02-202604070002",null,"47101170590000005900001","衬里隔膜阀阀体(金工完)","G41-150LBC-4\"","Q01010201(球阀盖注塑25-50)",3,1,"福建阀门金工车间","Valve",new DateTime(2026,4,7)),
                PC("02-202604070001","HB20260511001","41103140590000001400001","衬氟球阀球(金工完)","Q41-16C-DN300","Q01010102(球阀体挤压25-200)",2,1,"福建阀门金工车间","Valve",new DateTime(2026,4,7)),
                PC("100.02-202603110020","HB20260511003","41102140590000001100001","衬氟球阀阀盖(金工完)","Q41-16C-DN150","Q01010202(球阀盖挤压25-500)",4,1,"福建阀门金工车间","Valve",new DateTime(2026,3,11)),
                PC("100.02-202603110019","HB20260511003","41101140590000001100001","衬氟球阀阀体(金工完)","Q41-16C-DN150","000001(测试工艺路线)",4,1,"福建阀门金工车间","Valve",new DateTime(2026,3,11)),
                PC("02-202603050005","HB20260511002","41101140590000001000001","衬氟球阀阀体(金工完)","Q41-16C-DN125","Q01010101(球阀体挤压25-100)",5,0,"福建阀门金工车间","Valve",new DateTime(2026,3,5)),
                PC("02-202603050004","HB20260511002","41102140590000001000001","衬氟球阀阀盖(金工完)","Q41-16C-DN125","Q01010201(球阀盖注塑25-50)",5,0,"福建阀门金工车间","Valve",new DateTime(2026,3,5)),
                PC("02-202603050003",null,"31101171061080005000001","衬氟球阀阀体(衬里完)","Q41F46-150LBR-2\"","Q01010301(球阀球25-40)",6,0,"福建阀门衬里车间","Valve",new DateTime(2026,3,5)),
                PC("02-202603050002",null,"31102171061080005000001","衬氟球阀阀盖(衬里完)","Q41F46-150LBR-2\"","Q01010102(球阀体挤压25-200)",6,0,"福建阀门衬里车间","Valve",new DateTime(2026,3,5)),
                PC("02-202603050001",null,"21115059109000000100209000001","衬氟球阀(准成品)","Q41F46-25C-DN80","Q01010201(球阀盖注塑25-50)",4,0,"福建阀门装配车间","Valve",new DateTime(2026,3,5)),
                PC("02-202602280004","HB20260301001","41101140590000000800001","衬氟球阀阀体(金工完)","Q41-16C-DN100","Q01010101(球阀体挤压25-100)",8,1,"福建阀门金工车间","Valve",new DateTime(2026,2,28)),
                PC("02-202602280003","HB20260301001","41102140590000000800001","衬氟球阀阀盖(金工完)","Q41-16C-DN100","Q01010202(球阀盖挤压25-500)",8,1,"福建阀门包装车间","Valve",new DateTime(2026,2,28)),
            };

            await ctx.ProcessCards.AddRangeAsync(pipelineCards);
            await ctx.ProcessCards.AddRangeAsync(valveCards);
            await ctx.SaveChangesAsync();
        }

        // ── 生产工序报工种子 ──────────────────────────────
        if (!await ctx.ProductionTasks.IgnoreQueryFilters().AnyAsync())
        {
            var ptNow = DateTime.UtcNow;
            ProductionTask PT(string cardNo, string status, string matName, string spec,
                string matCode, DateTime? assignedAt, string process, string inspection,
                string? dept, string? machine) => new()
            {
                ProcessCardNo = cardNo, TaskStatus = status, MaterialName = matName, Spec = spec,
                MaterialCode = matCode, AssignedAt = assignedAt, Process = process,
                InspectionStatus = inspection, Department = dept, Machine = machine,
                TenantCode = DefaultTenant, CreateAt = ptNow, CreateBy = SeedUser,
                CreateName = "系统", UpdateAt = ptNow, UpdateBy = SeedUser, UpdateName = "系统",
            };

            var tasks = new List<ProductionTask>
            {
                PT("100.02-202603030007","生产中","衬氟球阀球(金工完)","Q41-16C-DN40","411031405900000050001",new DateTime(2026,3,3,9,39,0),"FJ023(钻小眼)","首检完成","福建阀门金工车间","CNC-001"),
                PT("100.02-202603030007","待开工","衬氟球阀球(金工完)","Q41-16C-DN40","411031405900000050001",new DateTime(2026,3,3,9,40,0),"FJ024(精车外圆)","待首检","福建阀门金工车间","CNC-002"),
                PT("02-2605180012","生产中","衬氟同心异径管(准成品)","TYJDJY 10C-DN80xDN50","71830041082110080600001",new DateTime(2026,5,18,8,0,0),"MP001(模压翻边)","首检完成","福建管件车间","模压-001"),
                PT("02-2605180012","待开工","衬氟同心异径管(准成品)","TYJDJY 10C-DN80xDN50","71830041082110080600001",new DateTime(2026,5,18,8,5,0),"WH001(外观检查)","待首检","福建管件车间","检测台-01"),
                PT("02-2605180011","生产中","衬氟同心异径管(准成品)","TYJDJY 10C-DN50xDN40","71830041082106060500001",new DateTime(2026,5,18,8,30,0),"MP001(模压翻边)","首检完成","福建管件车间","模压-002"),
                PT("02-2605180010","待开工","90度衬氟弯头(准成品)","WTDJY 10C-DN40","71230041082105050000004",new DateTime(2026,5,18,9,0,0),"MP002(弯管成型)","待首检","福建管道车间","弯管-001"),
                PT("02-2605180006","生产中","90度衬氟弯头(准成品)","WTDJY 10C-DN50","71230041082106060000004",new DateTime(2026,5,18,9,30,0),"MP002(弯管成型)","首检完成","福建管道车间","弯管-002"),
                PT("02-2605180005","生产中","90度衬氟弯头(准成品)","WTDJY 10C-DN80","71230041082110080000004",new DateTime(2026,5,18,9,35,0),"MP002(弯管成型)","首检完成","福建管道车间","弯管-003"),
                PT("02-2605180004","待开工","90度衬氟弯头(准成品)","WTDJY 10C-DN65","71230041082108070000004",new DateTime(2026,5,18,10,0,0),"MP002(弯管成型)","待首检","福建管道车间","弯管-004"),
                PT("02-2605140003","生产中","二型短接(准成品)","DJDJY 16C-DN40","75540041082000050000003",new DateTime(2026,5,14,8,0,0),"DX001(车螺纹)","首检完成","福建管道车间","车床-001"),
                PT("02-2605140002","已完成","一型短接(准成品)","DJ 16-DN40(φ85xφ40)","75541080000000050000001",new DateTime(2026,5,14,8,0,0),"DX001(车螺纹)","首检完成","福建管道车间","车床-002"),
                PT("02-202604210001","生产中","衬氟球阀阀体(衬里完)","Q41F46-150LBR-1 1/2\"","31101171061090005500001",new DateTime(2026,4,21,9,0,0),"CL001(衬里注塑)","首检完成","福建阀门衬里车间","注塑-001"),
                PT("02-202604170001","生产中","衬氟球阀阀盖(衬里完)","Q41F46-150LBR-1 1/2\"","31102171061090005500001",new DateTime(2026,4,17,9,0,0),"CL001(衬里注塑)","首检完成","福建阀门衬里车间","注塑-002"),
                PT("02-202604080003","待开工","衬氟球阀(准成品)","Q41F46-25C-DN100","21115059109000000109209000001",new DateTime(2026,4,8,10,0,0),"ZP001(装配)","待首检","福建阀门装配车间","装配台-001"),
                PT("02-202604080002","生产中","衬里隔膜阀阀体(金工完)","G41-150LBC-4\"","47101170590000005900001",new DateTime(2026,4,8,8,0,0),"FJ025(镗孔)","首检完成","福建阀门金工车间","CNC-003"),
                PT("100.02-202603110020","已完成","衬氟球阀阀盖(金工完)","Q41-16C-DN150","41102140590000001100001",new DateTime(2026,3,11,8,0,0),"FJ021(粗车)","首检完成","福建阀门金工车间","车床-003"),
                PT("100.02-202603110019","已完成","衬氟球阀阀体(金工完)","Q41-16C-DN150","41101140590000001100001",new DateTime(2026,3,11,9,0,0),"FJ021(粗车)","首检完成","福建阀门金工车间","车床-004"),
                PT("02-2605130005","生产中","90度衬氟弯头(准成品)","WTDJY 10C-DN100","71230041082112090000004",new DateTime(2026,5,13,8,0,0),"HJ001(焊接)","首检完成","福建管道电焊车间","焊机-001"),
                PT("02-2605130004","生产中","90度衬氟弯头(准成品)","WTDJY 10C-DN125","71230041082115120000004",new DateTime(2026,5,13,8,30,0),"HJ001(焊接)","待首检","福建管道电焊车间","焊机-002"),
                PT("02-2605130001","已完成","衬氟三通(准成品)","TDJY 10C-DN100","71230041082112090000002",new DateTime(2026,5,13,7,30,0),"HJ002(对焊)","首检完成","福建管道电焊车间","焊机-003"),
            };

            await ctx.ProductionTasks.AddRangeAsync(tasks);
            await ctx.SaveChangesAsync();
        }
    }
}
