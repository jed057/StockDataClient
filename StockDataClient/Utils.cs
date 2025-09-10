using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockDataClient
{
    public  class Utils
    {/// <summary>
     /// 检测A股股票代码并返回TradingView交易所代码
     /// </summary>
     /// <param name="code">股票代码（6位数字）</param>
     /// <returns>交易所代码（SZSE、SSE）或unknown</returns>
        public static string GetTradingViewExchange(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length != 6 || !IsAllDigits(code))
            {
                return "unknown";
            }

            char first = code[0];
            return first switch
            {
                '0' or '3' => "SZSE",// 深圳证券交易所
                '6' => "SSE",// 上海证券交易所
                '4' or '8' or '9' => "unsupported",// 北交所，但tradingview暂不支持
                _ => "unknown",
            };
        }

        private static bool IsAllDigits(string code)
        {
            foreach (char c in code)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }
    }
}
