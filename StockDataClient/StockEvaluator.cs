using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockDataClient
{
    public class StockScore
    {
        public double FundamentalStability { get; set; }  // 基本面稳定性分数
        public double SectorPotential { get; set; }        // 板块潜力分数
        public double TechnicalExplosiveness { get; set; } // 形态爆发力分数
        public double StockActivity { get; set; }          // 股性活跃度分数

        public double[] ToArray()
        {
            return new double[] { FundamentalStability, SectorPotential, TechnicalExplosiveness, StockActivity };
        }
    }

    public class StockEvaluator
    {
        // 计算基本面稳定性
        public double CalculateFundamentalStability(decimal debtRatio, decimal netProfitRatio, decimal peTtm)
        {
            double debtScore = debtRatio < 40 ? 100 : (debtRatio < 60 ? 70 : 50);  // 低负债高分
            double profitScore = netProfitRatio > 10 ? 100 : (netProfitRatio > 5 ? 80 : 50);  // 高净利润率高分
            double peScore = peTtm <= 0 ? 20 : (peTtm >= 10 && peTtm <= 30) ? 100 : (peTtm < 10 ? 80 : 50);  // 合理PE高分
            return (debtScore + profitScore + peScore) / 3;  // 加权平均
        }

        // 计算板块潜力
        public double CalculateSectorPotential(int addCount, int minusCount, string industryDetail, int listedDays)
        {
            double foreignScore = addCount > minusCount ? 100 : (addCount == minusCount ? 70 : 50);  // 外资加仓高分
            string[] hotSectors = { "新能源", "人工智能", "半导体", "生物科技" };  // 可配置热点板块列表
            double sectorScore = hotSectors.Contains(industryDetail) ? 100 : 60;  // 热点板块高分
            double listedScore = listedDays > 365 ? 100 : (listedDays > 180 ? 80 : 50);  // 上市成熟高分
            return (foreignScore + sectorScore + listedScore) / 3;
        }

        // 计算形态爆发力
        public double CalculateTechnicalExplosiveness(decimal glue6Pct, decimal poc, decimal vwap, decimal close)
        {
            double glueScore = glue6Pct < 8 ? 100 : (glue6Pct < 12 ? 70 : 50);  // 粘合度<8高分
            double positionScore = (close > vwap && close > poc) ? 100 : (close > vwap ? 80 : 60);  // 股价强势高分
            return (glueScore + positionScore) / 2;  // 当前数据有限，可扩展历史价格区间
        }

        // 计算股性活跃度
        public double CalculateStockActivity(decimal turnoverPerVolatility90, int limitUpDays, decimal volatility90, decimal vol, decimal volume30)
        {
            double turnoverVolScore = turnoverPerVolatility90 > 10 ? 100 : (turnoverPerVolatility90 > 5 ? 70 : 50);  // >10高分
            double limitUpScore = limitUpDays > 5 ? 100 : (limitUpDays > 2 ? 80 : 50);  // 多涨停高分
            double volScore = (volatility90 > 0.2m && volatility90 < 0.5m) ? 100 : 70;  // 适中波动高分
            double volumeScore = vol > volume30 ? 100 : 80;  // 放量高分
            return (turnoverVolScore + limitUpScore + volScore + volumeScore) / 4;
        }
    }
}
