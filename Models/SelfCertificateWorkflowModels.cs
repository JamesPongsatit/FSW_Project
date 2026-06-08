namespace AspnetCoreMvcFull.Models;

public sealed class SelfCertificateListViewModel
{
  public IReadOnlyList<SelfCertificateRequestMock> Requests { get; init; } = Array.Empty<SelfCertificateRequestMock>();
  public IReadOnlyList<SelfCertificateSourceType> SourceTypes { get; init; } = Array.Empty<SelfCertificateSourceType>();
  public IReadOnlyList<SelfCertificateKpi> Kpis { get; init; } = Array.Empty<SelfCertificateKpi>();
}

public sealed class SelfCertificateCreateViewModel
{
  public SelfCertificateSourceType SourceType { get; init; } = new();
  public SelfCertificateRequestMock Draft { get; init; } = new();
  public IReadOnlyList<SelfCertificateReferenceDocument> ReferenceDocuments { get; init; } = Array.Empty<SelfCertificateReferenceDocument>();
  public IReadOnlyList<SelfCertificateProductionLine> ProductionLines { get; init; } = Array.Empty<SelfCertificateProductionLine>();
  public IReadOnlyList<string> Countries { get; init; } = Array.Empty<string>();
  public IReadOnlyList<string> FisheryCheckpoints { get; init; } = Array.Empty<string>();
}

public sealed class SelfCertificateMonitorViewModel
{
  public SelfCertificateRequestMock Request { get; init; } = new();
  public IReadOnlyList<SelfCertificateTimelineEvent> Timeline { get; init; } = Array.Empty<SelfCertificateTimelineEvent>();
  public IReadOnlyList<SelfCertificateLinkCheck> LinkChecks { get; init; } = Array.Empty<SelfCertificateLinkCheck>();
  public IReadOnlyList<SelfCertificateWeightCut> WeightCuts { get; init; } = Array.Empty<SelfCertificateWeightCut>();
}

public sealed class SelfCertificateOfficerReviewViewModel
{
  public IReadOnlyList<SelfCertificateRequestMock> Queue { get; init; } = Array.Empty<SelfCertificateRequestMock>();
  public SelfCertificateRequestMock Selected { get; init; } = new();
  public IReadOnlyList<SelfCertificateLinkCheck> LinkChecks { get; init; } = Array.Empty<SelfCertificateLinkCheck>();
  public IReadOnlyList<SelfCertificateTimelineEvent> Timeline { get; init; } = Array.Empty<SelfCertificateTimelineEvent>();
}

public sealed class SelfCertificateChangeViewModel
{
  public string Mode { get; init; } = "amend";
  public string Title { get; init; } = string.Empty;
  public string Description { get; init; } = string.Empty;
  public SelfCertificateRequestMock Certificate { get; init; } = new();
  public IReadOnlyList<SelfCertificateWeightCut> WeightCuts { get; init; } = Array.Empty<SelfCertificateWeightCut>();
}

public sealed class SelfCertificateSourceType
{
  public string Key { get; init; } = string.Empty;
  public string Title { get; init; } = string.Empty;
  public string Subtitle { get; init; } = string.Empty;
  public string Description { get; init; } = string.Empty;
  public string Icon { get; init; } = "ri-file-list-3-line";
  public string Tone { get; init; } = "primary";
  public string CreateAction { get; init; } = "CreateImport";
  public IReadOnlyList<string> RequiredReferences { get; init; } = Array.Empty<string>();
}

public sealed class SelfCertificateRequestMock
{
  public string RequestNo { get; init; } = string.Empty;
  public string ReceiveNo { get; init; } = string.Empty;
  public string CertificateNo { get; init; } = string.Empty;
  public string SourceTypeKey { get; init; } = string.Empty;
  public string SourceTypeName { get; init; } = string.Empty;
  public string Exporter { get; init; } = string.Empty;
  public string AuthorizedPerson { get; init; } = string.Empty;
  public string FactoryApprovalNo { get; init; } = string.Empty;
  public string ProductName { get; init; } = string.Empty;
  public string ScientificName { get; init; } = string.Empty;
  public string HsCode { get; init; } = string.Empty;
  public string DestinationCountry { get; init; } = string.Empty;
  public string ExportDate { get; init; } = string.Empty;
  public string Checkpoint { get; init; } = string.Empty;
  public string StatusKey { get; init; } = "draft";
  public string StatusText { get; init; } = "ร่างคำขอ";
  public string StatusTone { get; init; } = "secondary";
  public decimal NetWeightKg { get; init; }
  public decimal RawMaterialWeightKg { get; init; }
  public bool IsSigned { get; init; }
  public bool HasTradeMeasureBlock { get; init; }
  public bool HasSanitaryWarning { get; init; }
}

public sealed class SelfCertificateReferenceDocument
{
  public string SourceSystem { get; init; } = string.Empty;
  public string DocumentType { get; init; } = string.Empty;
  public string DocumentNo { get; init; } = string.Empty;
  public string IssueDate { get; init; } = string.Empty;
  public string Issuer { get; init; } = string.Empty;
  public decimal RemainingWeightKg { get; init; }
  public string StatusText { get; init; } = "พร้อมใช้";
  public string StatusTone { get; init; } = "success";
}

public sealed class SelfCertificateProductionLine
{
  public string LotNo { get; init; } = string.Empty;
  public string ProductName { get; init; } = string.Empty;
  public string ProcessDate { get; init; } = string.Empty;
  public string InvoiceNo { get; init; } = string.Empty;
  public decimal PackageCount { get; init; }
  public decimal NetWeightKg { get; init; }
  public decimal RawMaterialWeightKg { get; init; }
}

public sealed class SelfCertificateLinkCheck
{
  public string ReferenceType { get; init; } = string.Empty;
  public string ReferenceNo { get; init; } = string.Empty;
  public string ExportLot { get; init; } = string.Empty;
  public string TradeMeasure { get; init; } = string.Empty;
  public string SanitaryMeasure { get; init; } = string.Empty;
  public string ResultText { get; init; } = string.Empty;
  public string ResultTone { get; init; } = "secondary";
}

public sealed class SelfCertificateWeightCut
{
  public string ReferenceType { get; init; } = string.Empty;
  public string ReferenceNo { get; init; } = string.Empty;
  public decimal BeforeKg { get; init; }
  public decimal CutKg { get; init; }
  public decimal RemainingKg { get; init; }
  public string CutAt { get; init; } = string.Empty;
  public string StatusText { get; init; } = string.Empty;
}

public sealed class SelfCertificateTimelineEvent
{
  public string Title { get; init; } = string.Empty;
  public string Description { get; init; } = string.Empty;
  public string Actor { get; init; } = string.Empty;
  public string Time { get; init; } = string.Empty;
  public string Tone { get; init; } = "primary";
  public string Icon { get; init; } = "ri-record-circle-line";
}

public sealed class SelfCertificateKpi
{
  public string Title { get; init; } = string.Empty;
  public string Value { get; init; } = string.Empty;
  public string Caption { get; init; } = string.Empty;
  public string Tone { get; init; } = "primary";
  public string Icon { get; init; } = "ri-file-list-3-line";
}

public static class SelfCertificateMockupFactory
{
  public static SelfCertificateListViewModel BuildList()
  {
    var requests = Requests();

    return new SelfCertificateListViewModel
    {
      Requests = requests,
      SourceTypes = SourceTypes(),
      Kpis = new[]
      {
        new SelfCertificateKpi { Title = "คำขอทั้งหมด", Value = requests.Count.ToString(), Caption = "รวมร่างและออกหนังสือแล้ว", Tone = "primary", Icon = "ri-file-list-3-line" },
        new SelfCertificateKpi { Title = "รอเจ้าหน้าที่", Value = requests.Count(x => x.StatusKey is "submitted" or "reviewing").ToString(), Caption = "รอตรวจเอกสารและลิงก์ข้อมูล", Tone = "warning", Icon = "ri-time-line" },
        new SelfCertificateKpi { Title = "ออกหนังสือแล้ว", Value = requests.Count(x => x.StatusKey == "approved").ToString(), Caption = "พร้อม PDF/A-3 และตัดน้ำหนัก", Tone = "success", Icon = "ri-file-pdf-2-line" },
        new SelfCertificateKpi { Title = "ติดมาตรการ", Value = requests.Count(x => x.HasTradeMeasureBlock || x.HasSanitaryWarning).ToString(), Caption = "ต้องตรวจ RMBS/IMD/P1/P2", Tone = "danger", Icon = "ri-error-warning-line" }
      }
    };
  }

  public static SelfCertificateCreateViewModel BuildCreate(string sourceKey)
  {
    var sourceType = SourceTypes().FirstOrDefault(x => x.Key == sourceKey) ?? SourceTypes().First();

    return new SelfCertificateCreateViewModel
    {
      SourceType = sourceType,
      Draft = Requests().FirstOrDefault(x => x.SourceTypeKey == sourceKey) ?? Requests().First(),
      ReferenceDocuments = ReferenceDocuments(sourceKey),
      ProductionLines = ProductionLines(sourceKey),
      Countries = new[] { "ญี่ปุ่น", "สหรัฐอเมริกา", "เกาหลีใต้", "ออสเตรเลีย", "แคนาดา" },
      FisheryCheckpoints = new[] { "ด่านตรวจประมงสมุทรสาคร", "ด่านตรวจประมงสงขลา", "ด่านตรวจประมงชลบุรี", "ด่านตรวจประมงภูเก็ต" }
    };
  }

  public static SelfCertificateMonitorViewModel BuildMonitor(string? requestNo)
  {
    var request = FindRequest(requestNo);
    return new SelfCertificateMonitorViewModel
    {
      Request = request,
      Timeline = Timeline(request),
      LinkChecks = LinkChecks(request.SourceTypeKey),
      WeightCuts = WeightCuts(request)
    };
  }

  public static SelfCertificateOfficerReviewViewModel BuildOfficerReview(string? requestNo)
  {
    var selected = FindRequest(requestNo);
    return new SelfCertificateOfficerReviewViewModel
    {
      Queue = Requests().Where(x => x.StatusKey is "submitted" or "reviewing" or "need-correction").ToArray(),
      Selected = selected,
      LinkChecks = LinkChecks(selected.SourceTypeKey),
      Timeline = Timeline(selected)
    };
  }

  public static SelfCertificateChangeViewModel BuildChange(string mode, string? requestNo)
  {
    var certificate = FindRequest(requestNo);
    var isReturn = mode == "return";
    var isCancel = mode == "cancel";

    return new SelfCertificateChangeViewModel
    {
      Mode = mode,
      Certificate = certificate,
      WeightCuts = WeightCuts(certificate),
      Title = isReturn ? "ขอคืนน้ำหนักหนังสือรับรอง" : isCancel ? "ขอยกเลิกหนังสือรับรอง" : "ขอเปลี่ยนแปลงหนังสือรับรอง",
      Description = isReturn
        ? "จำลองการคืนยอดน้ำหนักบางส่วนหรือทั้งหมดกลับไปยัง RMBS1/IMD/P1/P2"
        : isCancel
          ? "จำลองการยกเลิกหนังสือรับรองและคืนสถานะเอกสารอ้างอิง"
          : "จำลองการแก้ไขข้อมูลหนังสือรับรองแบบ Paperless พร้อมบันทึกเหตุผลและหลักฐาน"
    };
  }

  public static IReadOnlyList<SelfCertificateSourceType> SourceTypes() => new[]
  {
    new SelfCertificateSourceType
    {
      Key = "import",
      Title = "วัตถุดิบจากการนำเข้า",
      Subtitle = "Import Source Certificate",
      Description = "อ้างอิง RMBS1 หรือ IMD เพื่อนำไปออก Self Certificate และตัดน้ำหนักเมื่ออนุมัติ",
      Icon = "ri-ship-line",
      Tone = "primary",
      CreateAction = "CreateImport",
      RequiredReferences = new[] { "RMBS1", "IMD", "RMBS2" }
    },
    new SelfCertificateSourceType
    {
      Key = "aquaculture",
      Title = "เพาะเลี้ยงในประเทศไทย",
      Subtitle = "Aquaculture Source",
      Description = "อ้างอิง MD, FMD, APPD หรือ AFPD พร้อมระบุน้ำหนักวัตถุดิบและผลิตภัณฑ์",
      Icon = "ri-seedling-line",
      Tone = "success",
      CreateAction = "CreateAquaculture",
      RequiredReferences = new[] { "MD", "FMD", "APPD", "AFPD" }
    },
    new SelfCertificateSourceType
    {
      Key = "domestic-trade",
      Title = "ซื้อขายในประเทศไทย",
      Subtitle = "Domestic Trade Source",
      Description = "อ้างอิงใบเสร็จ ใบกำกับสินค้า หรือเอกสารซื้อขายอื่นเพื่อแจ้งแหล่งที่มา",
      Icon = "ri-store-2-line",
      Tone = "warning",
      CreateAction = "CreateDomesticTrade",
      RequiredReferences = new[] { "Receipt", "Invoice", "Trade Document" }
    },
    new SelfCertificateSourceType
    {
      Key = "thai-marine-catch",
      Title = "ทำประมงโดยเรือประมงไทย (ทะเล)",
      Subtitle = "Thai Flagged Marine Catch",
      Description = "จำลองการเชื่อมโยง MCPD/TFCC/Sandbox ตาม TOR เมื่อระบบจริงยังไม่เปิดเชื่อมโยง",
      Icon = "ri-sailboat-line",
      Tone = "info",
      CreateAction = "CreateThaiMarineCatch",
      RequiredReferences = new[] { "MCPD", "TFCC Sandbox", "Catch Certificate" }
    },
    new SelfCertificateSourceType
    {
      Key = "thai-inland-catch",
      Title = "ทำประมงน้ำจืด/ไม่ใช้เครื่องมือประมง",
      Subtitle = "Thai Inland Catch",
      Description = "จำลองเอกสารแสดงแหล่งที่มาจากประมงในประเทศตาม TOR",
      Icon = "ri-water-flash-line",
      Tone = "secondary",
      CreateAction = "CreateThaiInlandCatch",
      RequiredReferences = new[] { "แหล่งจับ", "เอกสารผู้รวบรวม", "หนังสือรับรองแหล่งที่มา" }
    }
  };

  private static SelfCertificateRequestMock FindRequest(string? requestNo)
  {
    if (string.IsNullOrWhiteSpace(requestNo))
      return Requests().First(x => x.StatusKey == "submitted");

    return Requests().FirstOrDefault(x => x.RequestNo == requestNo || x.CertificateNo == requestNo) ?? Requests().First();
  }

  private static IReadOnlyList<SelfCertificateRequestMock> Requests() => new[]
  {
    Request("SC-IMP-2026-000128", "RCV-2026-04-00581", "SC-DOF-2026-00091", "import", "วัตถุดิบจากการนำเข้า", "Frozen White Shrimp", "Litopenaeus vannamei", "0306.17", "ญี่ปุ่น", "submitted", "ยื่นคำขอแล้ว", "primary", 16900, 18200, true, false, true),
    Request("SC-AQUA-2026-000041", "RCV-2026-04-00412", "SC-DOF-2026-00088", "aquaculture", "เพาะเลี้ยงในประเทศไทย", "Frozen Vannamei Shrimp", "Litopenaeus vannamei", "0306.17", "เกาหลีใต้", "approved", "ออกหนังสือแล้ว", "success", 9400, 10200, true, false, false),
    Request("SC-DOM-2026-000056", "RCV-2026-04-00459", "-", "domestic-trade", "ซื้อขายในประเทศไทย", "Frozen Squid Tube", "Loligo spp.", "0307.43", "สหรัฐอเมริกา", "draft", "ร่างคำขอ", "secondary", 6200, 7000, false, false, false),
    Request("SC-MAR-2026-000019", "RCV-2026-04-00321", "-", "thai-marine-catch", "ทำประมงโดยเรือประมงไทย (ทะเล)", "Frozen Skipjack Tuna", "Katsuwonus pelamis", "0303.43", "ออสเตรเลีย", "need-correction", "แจ้งแก้ไข", "warning", 11800, 12500, true, true, false),
    Request("SC-INL-2026-000012", "RCV-2026-04-00290", "-", "thai-inland-catch", "ทำประมงน้ำจืด/ไม่ใช้เครื่องมือประมง", "Freshwater Fish Fillet", "Pangasianodon hypophthalmus", "0304.62", "แคนาดา", "reviewing", "เจ้าหน้าที่ตรวจสอบ", "info", 4300, 5100, true, false, false)
  };

  private static SelfCertificateRequestMock Request(
    string requestNo,
    string receiveNo,
    string certificateNo,
    string sourceKey,
    string sourceName,
    string product,
    string scientificName,
    string hsCode,
    string country,
    string statusKey,
    string statusText,
    string statusTone,
    decimal netWeight,
    decimal rawWeight,
    bool signed,
    bool tradeBlock,
    bool sanitaryWarning) => new()
    {
      RequestNo = requestNo,
      ReceiveNo = receiveNo,
      CertificateNo = certificateNo,
      SourceTypeKey = sourceKey,
      SourceTypeName = sourceName,
      Exporter = "บริษัท อินโนเวชั่นส์ โซลูชั่น แอนด์ เซอร์วิส จำกัด",
      AuthorizedPerson = "นางทิศากร ทองประทุม",
      FactoryApprovalNo = "TH-SMK-042",
      ProductName = product,
      ScientificName = scientificName,
      HsCode = hsCode,
      DestinationCountry = country,
      ExportDate = "27/04/2026",
      Checkpoint = "ด่านตรวจประมงสมุทรสาคร",
      StatusKey = statusKey,
      StatusText = statusText,
      StatusTone = statusTone,
      NetWeightKg = netWeight,
      RawMaterialWeightKg = rawWeight,
      IsSigned = signed,
      HasTradeMeasureBlock = tradeBlock,
      HasSanitaryWarning = sanitaryWarning
    };

  private static IReadOnlyList<SelfCertificateReferenceDocument> ReferenceDocuments(string sourceKey) => sourceKey switch
  {
    "aquaculture" => new[]
    {
      Ref("FSW", "MD", "MD-2026-008812", "20/04/2026", "กรมประมง", 12000, "พร้อมใช้", "success"),
      Ref("FSW", "APPD", "APPD-2026-001105", "19/04/2026", "สหกรณ์ผู้เลี้ยงกุ้งสมุทรสาคร", 8500, "พร้อมใช้", "success")
    },
    "domestic-trade" => new[]
    {
      Ref("นอกระบบ", "Receipt", "RC-2026-001284", "24/04/2026", "บริษัท ไทยมารีนซัพพลาย จำกัด", 7000, "รอตรวจหลักฐาน", "warning"),
      Ref("นอกระบบ", "Invoice", "INV-2026-00991", "24/04/2026", "บริษัท ไทยมารีนซัพพลาย จำกัด", 7000, "พร้อมใช้", "success")
    },
    "thai-marine-catch" => new[]
    {
      Ref("TFCC Sandbox", "MCPD", "MCPD-2026-0441", "18/04/2026", "ระบบตรวจสอบย้อนกลับเรือประมงไทย", 12500, "ติดมาตรการประเทศคู่ค้า", "danger")
    },
    "thai-inland-catch" => new[]
    {
      Ref("Mock Data", "Domestic Catch Source", "INL-SRC-2026-0012", "19/04/2026", "ผู้รวบรวมสัตว์น้ำจังหวัดนครปฐม", 5100, "พร้อมใช้", "success")
    },
    _ => new[]
    {
      Ref("FSW", "RMBS1", "10604204211700000090", "16/02/2026", "PPS/RMBS", 11500, "พร้อมใช้", "success"),
      Ref("FSW", "IMD", "IMD-2026-7781", "20/04/2026", "FSW Import", 5400, "รอตรวจเอกสารเพิ่ม", "warning")
    }
  };

  private static SelfCertificateReferenceDocument Ref(string source, string type, string no, string date, string issuer, decimal remain, string status, string tone) => new()
  {
    SourceSystem = source,
    DocumentType = type,
    DocumentNo = no,
    IssueDate = date,
    Issuer = issuer,
    RemainingWeightKg = remain,
    StatusText = status,
    StatusTone = tone
  };

  private static IReadOnlyList<SelfCertificateProductionLine> ProductionLines(string sourceKey) => new[]
  {
    new SelfCertificateProductionLine
    {
      LotNo = sourceKey == "import" ? "RMBS2-1AK41" : "P2-APR-02",
      ProductName = sourceKey == "domestic-trade" ? "Frozen Squid Tube" : "Frozen White Shrimp",
      ProcessDate = "24/04/2026",
      InvoiceNo = "INV-EXP-2026-0417",
      PackageCount = 1300,
      NetWeightKg = 6500,
      RawMaterialWeightKg = 7100
    },
    new SelfCertificateProductionLine
    {
      LotNo = sourceKey == "import" ? "RMBS2-1AK42" : "P2-APR-03",
      ProductName = sourceKey == "thai-marine-catch" ? "Frozen Skipjack Tuna" : "Frozen White Shrimp",
      ProcessDate = "25/04/2026",
      InvoiceNo = "INV-EXP-2026-0417",
      PackageCount = 2080,
      NetWeightKg = 10400,
      RawMaterialWeightKg = 11100
    }
  };

  private static IReadOnlyList<SelfCertificateLinkCheck> LinkChecks(string sourceKey) => sourceKey switch
  {
    "thai-marine-catch" => new[]
    {
      Link("MCPD", "MCPD-2026-0441", "TFCC-SBX-001", "Australia Catch Requirement", "ผ่าน HACCP", "ติดมาตรการประเทศคู่ค้า", "danger")
    },
    "domestic-trade" => new[]
    {
      Link("Receipt", "RC-2026-001284", "P2-APR-02", "ไม่พบมาตรการ", "รอเอกสารผู้ขาย", "รอตรวจหลักฐาน", "warning")
    },
    _ => new[]
    {
      Link("RMBS1", "10604204211700000090", "RMBS2-1AK41, RMBS2-1AK42", "Japan Import Traceability", "ผ่าน HACCP", "เชื่อมโยงครบถ้วน", "success"),
      Link("IMD", "IMD-2026-7781", "RMBS2-1AK43", "Japan Sanitary Requirement", "Residue Monitoring", "รอตรวจเอกสารเพิ่ม", "warning")
    }
  };

  private static SelfCertificateLinkCheck Link(string type, string no, string lot, string trade, string sanitary, string result, string tone) => new()
  {
    ReferenceType = type,
    ReferenceNo = no,
    ExportLot = lot,
    TradeMeasure = trade,
    SanitaryMeasure = sanitary,
    ResultText = result,
    ResultTone = tone
  };

  private static IReadOnlyList<SelfCertificateWeightCut> WeightCuts(SelfCertificateRequestMock request) => request.StatusKey == "approved"
    ? new[]
      {
        new SelfCertificateWeightCut
        {
          ReferenceType = request.SourceTypeKey == "import" ? "RMBS1" : "เอกสารแหล่งที่มา",
          ReferenceNo = request.SourceTypeKey == "import" ? "10604204211700000090" : "MD-2026-008812",
          BeforeKg = request.RawMaterialWeightKg,
          CutKg = request.NetWeightKg,
          RemainingKg = request.RawMaterialWeightKg - request.NetWeightKg,
          CutAt = "27/04/2026 14:30",
          StatusText = "ตัดน้ำหนักแล้ว"
        }
      }
    : Array.Empty<SelfCertificateWeightCut>();

  private static IReadOnlyList<SelfCertificateTimelineEvent> Timeline(SelfCertificateRequestMock request)
  {
    var events = new List<SelfCertificateTimelineEvent>
    {
      Event("บันทึกร่างคำขอ", "ระบบสร้างเลขคำขอและบันทึกข้อมูลส่วนหัว", "ผู้ประกอบการ", "27/04/2026 10:20", "secondary", "ri-draft-line")
    };

    if (request.IsSigned)
      events.Add(Event("ลงลายมือชื่ออิเล็กทรอนิกส์", "ยืนยัน PIN และรับรองข้อมูลในคำขอ", "ผู้รับมอบอำนาจ", "27/04/2026 11:02", "primary", "ri-quill-pen-line"));

    if (request.StatusKey != "draft")
      events.Add(Event("ยื่นคำขอ", "ส่งคำขอให้หน่วยงานที่เลือกและออกเลขรับคำขอ", "ระบบ", "27/04/2026 11:05", "info", "ri-send-plane-line"));

    if (request.StatusKey is "reviewing" or "need-correction" or "approved")
      events.Add(Event("ตรวจสอบเอกสารและลิงก์ข้อมูล", "ตรวจ RMBS/IMD/P1/P2 มาตรการประเทศคู่ค้า และมาตรการสุขอนามัย", "เจ้าหน้าที่ กตส.", "27/04/2026 13:10", request.StatusKey == "need-correction" ? "warning" : "info", "ri-search-eye-line"));

    if (request.StatusKey == "approved")
      events.Add(Event("อนุมัติและออกหนังสือ", "ออก Self Certificate PDF/A-3 และตัดน้ำหนักเอกสารอ้างอิง", "เจ้าหน้าที่ กตส.", "27/04/2026 14:30", "success", "ri-file-pdf-2-line"));

    return events;
  }

  private static SelfCertificateTimelineEvent Event(string title, string description, string actor, string time, string tone, string icon) => new()
  {
    Title = title,
    Description = description,
    Actor = actor,
    Time = time,
    Tone = tone,
    Icon = icon
  };
}
