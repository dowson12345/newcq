
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public static class StringExtention
{
    private static char[] ChineseArr = { '零', '一', '二', '三', '四', '五', '六', '七', '八', '九' };
    private static char[] chars = new char[16];
    public static string ToChinese(this string inputNum)
    {
        if (chars.Length < inputNum.Length)
        {
            throw new Exception("字符串太长");
        }
        Span<char> span = chars;
        ReadOnlySpan<char> inputSpan = inputNum.AsSpan();
        for (int i = 0; i < inputSpan.Length; i++)
        {
            span[i] = ChineseArr[inputSpan[i] - 48];
        }
        return new string(span.Slice(0, inputSpan.Length));
    }
}
