using System;

namespace CuraHMS.Data.Models.Common
{

    public static class CommonFunction
    {
        private static String[] units = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        private static String[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        public static string AmountInWords(double Amount)
        {
            try
            {
                Int64 amount_int = (Int64)Amount;
                Int64 amount_dec = (Int64)Math.Round((Amount - (double)(amount_int)) * 100);
                if (amount_dec == 0)
                {
                    return ConvertAmount(amount_int) + " Only.";
                }
                else
                {
                    return ConvertAmount(amount_int) + " Point " + ConvertAmount(amount_dec) + " Only.";
                }
            }
            catch (Exception)
            {
                return "Invalid Input";
            }

        }

        private static String ConvertAmount(Int64 i)
        {
            //if (i == 0) return "Zero";

            if (i < 20)
            {
                return units[i];
            }
            if (i < 100)
            {
                return tens[i / 10] + ((i % 10 > 0) ? " " + ConvertAmount(i % 10) : "");
            }
            if (i < 1000)
            {
                return units[i / 100] + " Hundred"
                        + ((i % 100 > 0) ? " And " + ConvertAmount(i % 100) : "");
            }
            if (i < 100000)
            {
                return ConvertAmount(i / 1000) + " Thousand "
                + ((i % 1000 > 0) ? " " + ConvertAmount(i % 1000) : "");
            }
            if (i < 10000000)
            {
                return ConvertAmount(i / 100000) + " Lakh "
                        + ((i % 100000 > 0) ? " " + ConvertAmount(i % 100000) : "");
            }
            //if (i < 1000000000)
            //{
            return ConvertAmount(i / 10000000) + " Crore "
                    + ((i % 10000000 > 0) ? " " + ConvertAmount(i % 10000000) : "");
            //}
            //return Convert(i / 1000000000) + " Arab "
            //        + ((i % 1000000000 > 0) ? " " + Convert(i % 1000000000) : "");
        }

        // Convert Amount in words not used
        // Start Code
        //public static string MoneyConvFn(string MVal)
        //{
        //    string TxtMon = MVal;
        //    string iout = "";

        //    if (TxtMon.Trim().Length > 18)
        //    {
        //        iout = "Maximum 18 digits only Allowed";
        //    }
        //    else
        //    {
        //        iout = NToW(TxtMon.Trim());
        //    }

        //    return iout;
        //}

        //public static string NToW(string ParaNum)
        //{

        //    if (ParaNum.Length > 18)
        //    {
        //        return "Maximum 18 digits only Allowed";
        //    }
        //    decimal a1 = Convert.ToDecimal(ParaNum);
        //    Int64 a2 = (Int64)decimal.Floor(a1);
        //    decimal a3 = a1 - a2;
        //    if (a2.ToString().Length > 18)
        //    {
        //        return "Maximum 18 digits only Allowed";
        //    }

        //    Int64 Part1 = default(Int64);
        //    Int64 Part2 = default(Int64);
        //    Int64 Part3 = default(Int64);
        //    Int64 TempV1 = default(Int64);
        //    Int64 TempV2 = default(Int64);
        //    TempV1 = TempV2 = Part1 = Part2 = Part3 = 0;
        //    Int64 Fr = (Int64)(a3 * 100);
        //    TempV1 = a2;

        //    TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
        //    Part1 = TempV1 - TempV2 * 10000000;
        //    TempV1 = TempV2;

        //    if (TempV1 >= 10000000)
        //    {
        //        TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
        //        Part2 = TempV1 - TempV2 * 10000000;
        //        TempV1 = TempV2;
        //    }
        //    else
        //    {
        //        Part2 = TempV1;
        //        TempV1 = 0;
        //    }

        //    if (TempV1 >= 10000000)
        //    {
        //        TempV2 = (Int64)decimal.Floor(TempV1 / 10000000);
        //        Part3 = TempV1 - TempV2 * 10000000;
        //        TempV1 = TempV2;
        //    }
        //    else
        //    {
        //        Part3 = TempV1;
        //        TempV1 = 0;
        //    }
        //    if (TempV1 >= 10000000)
        //    {
        //        return "Rupees Conversion Error: Number exceeds the Length 21 digits";
        //    }

        //    string NName = "";
        //    int ln = NName.Trim().Length;

        //    if (Part3 > 0)
        //    {
        //        NName = NName.Trim() + NToWConv(Part3.ToString()) + " Crore Crore ";
        //    }
        //    if (Part2 > 0)
        //    {
        //        if (Part2 == 1)
        //        {
        //            NName = NName.Trim() + "" + NToWConv(Part2.ToString()) + " Crore ";
        //        }
        //        else
        //        {
        //            NName = NName.Trim() + "" + NToWConv(Part2.ToString()) + " Crores ";
        //        }
        //    }
        //    if (Part1 > 0)
        //    {
        //        NName = NName.Trim() + "" + NToWConv(Part1.ToString());
        //    }
        //    if (NName.Trim().Length > 0)
        //    {
        //        NName = " " + NName;
        //        //NName = "Rupees " + NName;
        //    }
        //    if (Fr > 0)
        //    {
        //        if (NName.Trim().Length > 0)
        //        {
        //            NName = NName.Trim() + " And " + NToWConv(Fr.ToString()) + " Paise";
        //        }
        //        else
        //        {
        //            NName = NToWConv(Fr.ToString()) + " Paise";
        //        }
        //    }
        //    if (NName.Trim().Length > 0)
        //    {
        //        NName = NName + " Rupees Only";
        //    }
        //    return NName;
        //}

        //private static string NToWConv(String aaa)
        //{
        //    Int64[] no = new Int64[10];
        //    int k = 0;
        //    string a = "";
        //    k = aaa.Length;
        //    for (int j = 0; j <= 6; j++)
        //    {
        //        if (k > 0)
        //        {
        //            no[j] = Convert.ToInt64(aaa.Substring(k - 1, 1));
        //        }
        //        else
        //        {
        //            no[j] = 0;
        //        }
        //        k = k - 1;
        //    }

        //    a = a + sxsn(no[6], no[5]);
        //    a = a + frfv(no[4], no[3]);
        //    a = a + three(no[2]);

        //    if (a.Trim().Length > 0)
        //    {
        //        if (no[1] != 0 || no[0] != 0)
        //        {
        //            a = a + " And ";
        //        }
        //    }

        //    a = a + two(no[1], no[0]);
        //    if (no[1] != 1)
        //    {
        //        a = a + One(no[0]);
        //    }
        //    return a;
        //}

        //private static string sxsn(Int64 x, Int64 y)
        //{
        //    if (x == 0 && y == 0)
        //    {
        //        return "";
        //    }
        //    else
        //    {
        //        if (x != 0)
        //        {
        //            if (x != 1)
        //            {
        //                return two(x, y) + One(y) + " Lakhs ";
        //            }
        //            else
        //            {
        //                return two(x, y) + " Lakhs ";
        //            }
        //        }
        //        else
        //        {
        //            return One(y) + " Lakh ";
        //        }
        //    }
        //}
        //private static string frfv(Int64 x, Int64 y)
        //{
        //    if (x == 0 && y == 0)
        //    {
        //        return "";
        //    }
        //    else
        //    {
        //        if (x != 0)
        //        {
        //            if (x != 1)
        //            {
        //                return two(x, y) + One(y) + " Thousand ";
        //            }
        //            else
        //            {
        //                return two(x, y) + " Thousand ";
        //            }
        //        }
        //        else
        //        {
        //            return One(y) + " Thousand ";
        //        }
        //    }
        //}

        //private static string three(Int64 x)
        //{
        //    if (x != 0)
        //    {
        //        //to avoid empty hundred for 1000
        //        string xx = One(x) + " Hundred ";
        //        return xx;
        //    }
        //    else
        //    {
        //        return "";
        //    }
        //}

        //private static string two(Int64 x, Int64 y)
        //{
        //    switch (x)
        //    {
        //        case 1:
        //            switch (y)
        //            {
        //                case 0:
        //                    return "Ten";
        //                case 1:
        //                    return "Eleven";
        //                case 2:
        //                    return "Twelve";
        //                case 3:
        //                    return "Thirteen";
        //                case 4:
        //                    return "Fourteen";
        //                case 5:
        //                    return "Fifteen";
        //                case 6:
        //                    return "Sixteen";
        //                case 7:
        //                    return "Seventeen";
        //                case 8:
        //                    return "Eighteen";
        //                case 9:
        //                    return "Nineteen";
        //                default:
        //                    return "";
        //            }
        //            break;
        //        case 2:
        //            return "Twenty ";
        //        case 3:
        //            return "Thirty ";
        //        case 4:
        //            return "Forty ";
        //        case 5:
        //            return "Fifty ";
        //        case 6:
        //            return "Sixty ";
        //        case 7:
        //            return "Seventy ";
        //        case 8:
        //            return "Eighty ";
        //        case 9:
        //            return "Ninety ";
        //        default:
        //            return "";
        //    }
        //}

        //private static string One(Int64 x)
        //{
        //    switch (x)
        //    {
        //        case 1:
        //            return "One";
        //        case 2:
        //            return "Two";
        //        case 3:
        //            return "Three";
        //        case 4:
        //            return "Four";
        //        case 5:
        //            return "Five";
        //        case 6:
        //            return "Six";
        //        case 7:
        //            return "Seven";
        //        case 8:
        //            return "Eight";
        //        case 9:
        //            return "Nine";
        //        default:

        //            return "";
        //    }
        //}

        // End code : Convert Amount in words

    }
}
