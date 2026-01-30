using System;

public static class FontConverter
{
    /// <summary>
    /// カスタムフォントの数字を使いやすくするためのものです
    /// </summary>
    /// <param name="str">変換したい数字</param>
    /// <returns>変換後の数字を表示するための文字列</returns>
    public static string CharConversion(string numString)
    {
        string returnString = "";
        if(numString == null) return returnString;

        for(int i = 0; i < numString.Length; i++)
        {
            returnString += "<sprite=" + numString[i] + ">";
        }
        return returnString;
    }
}
