namespace StockDataClient
{
    // Add this class definition if not already present
    public class Condition
    {
        public string Logic { get; set; } = "";
        public string Table { get; set; } = "";
        public string Field { get; set; } = "";
        public string Op { get; set; } = "";
        public string OtherTable { get; set; } = "";
        public string OtherField { get; set; } = "";
        public string CalcOp { get; set; } = "";
        public string Value { get; set; } = "";
    }

    // JSON site configuration class
    public class SiteConfig
    {
        public List<Site> Sites { get; set; } = [];
    }

    public class Site
    {
        public string Name { get; set; } = "";
        public string UrlTemplate { get; set; } = "";
    }

    // JSON database configuration class
    public class DatabaseConfig
    {
        public List<Table> Tables { get; set; } = [];
    }

    public class Table
    {
        public string Name { get; set; } = "";
        public string Alias { get; set; } = "";
        public List<Field> Fields { get; set; } = [];
    }

    public class Field
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
    }

    public class HotPlate
    {
        public string Type { get; set; }
        public string Code { get; set; }
        public double? RiseAndFall { get; set; }
        public double? EtfRiseAndFall { get; set; }
        public int HotRankChg { get; set; }
        public int MarketId { get; set; }
        public string HotTag { get; set; }
        public string EtfProductId { get; set; }
        public string Rate { get; set; }
        public string EtfName { get; set; }
        public string Name { get; set; }
        public string Tag { get; set; }
        public int? EtfMarketId { get; set; }
        public int Order { get; set; }
    }

    // 用于反序列化 API 返回的 JSON 数据模型
    public class IndexFlashData
    {
        public ZdtData zdt_data { get; set; }
        public ZdfbData zdfb_data { get; set; }
        public JrbxData jrbx_data { get; set; }
        public double dppj_data { get; set; }
    }

    public class ZdtData
    {
        public List<string> zd_time { get; set; }
        public List<int> ztzs { get; set; }
        public List<int> dtzs { get; set; }
        public List<int> five { get; set; }
        public LastZdt last_zdt { get; set; }
    }

    public class LastZdt
    {
        public int ztzs { get; set; }
        public int dtzs { get; set; }
    }

    public class ZdfbData
    {
        public List<int> zdfb { get; set; }
        public int znum { get; set; }
        public int dnum { get; set; }
    }

    public class JrbxData
    {
        public List<string> time { get; set; }
        public List<double> data { get; set; }
        public List<double> zdf { get; set; }
        public double last_zdf { get; set; }
    }
}