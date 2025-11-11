using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.Classes
{
    /// <summary>
    /// Value Conversion. Use to convert the user input values from UI controls to the expected data types.
    /// </summary>
    
    public static class VC
    {
        #region Functions

        /// <summary>
        /// Checks if the value is null, if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static decimal? ToNullableDecimal(object value)
        {
            if (value == null)
            {
                return null;
            }
            else
            {
                return System.Convert.ToDecimal(value);
            }
        }

        /// <summary>
        /// Checks if the value is String.Empty, if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static decimal? ToNullableDecimal(string value)
        {
            if (value == String.Empty)
            {
                return null;
            }
            else
            {
                return System.Convert.ToDecimal(value);
            }
        }

        /// <summary>
        /// Checks if the value is 0, if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static decimal? ToNullableDecimal(decimal value)
        {
            if (value == 0)
            {
                return null;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Checks if the value is null, if so, returns 0, otherwise the original value.
        /// </summary>
        /// <param name="value">Nullable value</param>
        /// <returns></returns>
        public static Decimal ToDecimal(Decimal? value)
        {
            if (value == null)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToDecimal(value);
            }
        }

        /// <summary>
        /// Checks if the value is String.Empty, if so, returns 0, otherwise the original value.
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns></returns>
        public static Decimal ToDecimal(String value)
        {
            if (value == String.Empty)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToDecimal(value);
            }
        }

        /// <summary>
        /// Checks if the object value is String.Empty, if so, returns 0, otherwise the original value.
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns></returns>
        public static Decimal ToDecimal(object value)
        {
            if (ToString(value) == String.Empty)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToDecimal(value);
            }
        }

        /// <summary>
        /// Checks if the value is String.Empty, if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Nullable value from BO</param>
        /// <returns></returns>
        public static string ToString(decimal? value)
        {
            if (value == null)
            {
                return String.Empty;
            }
            else
            {
                return System.Convert.ToString(value);
            }
        }

        /// <summary>
        /// Checks if the value is null, if so, returns String.Empty, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static string ToString(object value)
        {
            if (value == null)
            {
                return String.Empty;
            }
            else
            {
                return System.Convert.ToString(value);
            }
        }

        /// <summary>
        /// Checks if the value is null, if so, returns 0, otherwise the original value.
        /// </summary>
        /// <param name="value">Nullable value</param>
        /// <returns></returns>
        public static int ToInt32(int? value)
        {
            if (value == null)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToInt32(value);
            }
        }

        /// <summary>
        /// Checks if the value is String.Empty, if so, returns 0, otherwise the original value.
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns></returns>
        public static int ToInt32(String value)
        {
            if (value == String.Empty)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToInt32(value);
            }
        }

        /// <summary>
        /// Checks if the object value is Empty, if so, returns 0, otherwise return int value.
        /// </summary>
        /// <param name="value">object value</param>
        /// <returns></returns>
        public static int ToInt32(object value)
        {
            if (value == null)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToInt32(value);
            }
        }

        /// <summary>
        /// Checks if the int value is Empty, if so, returns null, otherwise return int value.
        /// </summary>
        /// <param name="value">int value</param>
        /// <returns></returns>
        public static int? ToNullableInt32(int value)
        {
            if (value == 0)
            {
                return null;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Checks if the value is String.Empty, if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static Int32? ToNullableInt32(string value)
        {
            if (value == String.Empty)
            {
                return null;
            }
            else
            {
                return System.Convert.ToInt32(value);
            }
        }

        /// <summary>
        /// Checks if the object value is null if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static Int32? ToNullableInt32(object value)
        {
            if (value == null)
            {
                return null;
            }
            else
            {
                return System.Convert.ToInt32(value);
            }
        }

        /// <summary>
        /// Tries to parse the value to byte, if successful, returns the value, otherwise null.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static byte? ToNullableByte(string value)
        {
            byte bytReturn;
            if (byte.TryParse(value, out bytReturn) == false)
            {
                return null;
            }
            else
            {
                return bytReturn;
            }
        }

        /// <summary>
        /// Checks if the value is null, if so, returns DateTime.MinValue, otherwise the original value.
        /// </summary>
        /// <param name="value">Nullable value from BO</param>
        /// <returns></returns>
        public static DateTime? ToNullableDateTime(DateTime value)
        {
            if (value == DateTime.MinValue)
            {
                return null;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Tries to parse the value to byte, if successful, returns the value, otherwise zero.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static byte ToByte(object value)
        {
            byte bytReturn;
            if (byte.TryParse(VC.ToString(value), out bytReturn) == false)
            {
                return 0;
            }
            else
            {
                return bytReturn;
            }
        }

        /// <summary>
        /// Tries to parse the value to bool, if successful, returns the true, otherwise false.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static bool ToBoolean(object value)
        {
            bool boolReturn;
            if (bool.TryParse(VC.ToString(value), out boolReturn) == false)
            {
                return false;
            }
            else
            {
                return boolReturn;
            }
        }

        /// <summary>
        /// Checks if the value is null, if so, returns DateTime.MinValue, otherwise the original value.
        /// </summary>
        /// <param name="value">Nullable value from BO</param>
        /// <returns></returns>
        public static DateTime ToDateTime(DateTime? value)
        {
            if (value == null)
            {
                return DateTime.MinValue;
            }
            else
            {
                return System.Convert.ToDateTime(value);
            }
        }

        /// <summary>
        /// Standard rounding method for amount in MTPOS application.
        /// </summary>
        /// <param name="decAmount">Amount</param>
        /// <param name="intPlace">Precision</param>
        /// <returns></returns>
        public static decimal Round(decimal decAmount)
        {
            return ToDecimal(String.Format("{0:F2}", decAmount));
        }

        /// <summary>
        /// Standard rounding method for amount in MTPOS application.
        /// </summary>
        /// <param name="decAmount">decAmount</param>
        /// <param name="intPlace">intPrecision</param>
        /// <returns></returns>
        public static decimal Round(decimal decAmount, int intPrecision)
        {
            return (decimal.Round(decAmount, intPrecision, MidpointRounding.AwayFromZero));
        }

        /// <summary>
        /// Prefixes currency symbol.
        /// </summary>
        /// <param name="decAmount"></param>
        /// <returns></returns>
        public static String ToCurrencyString(decimal decAmount)
        {
            return "$" + Convert.ToString(decAmount);
        }

        /// <summary>
        /// Format with Currency string
        /// </summary>
        /// <param name="decAmount"></param>
        /// <returns></returns>
        public static String ToCurrencyFormat(decimal decAmount)
        {
            if (decAmount >= 0)
            {
                return String.Format("{0:C2}", decAmount);
            }
            else
            {
                return ("-" + String.Format("{0:C2}", decAmount));
            }
        }

        /// <summary>
        /// Format string for string and Precision
        /// </summary>
        /// <param name="decAmount"></param>
        /// <returns></returns>
        public static String ToStringFormat(string strText, int intPrecision)
        {
            if (strText.Trim() != String.Empty)
            {
                //Check for Precision
                switch (intPrecision)
                {
                    case 1:
                        break;
                    case 2:
                        strText = String.Format("{0:0.00}", VC.ToDecimal(strText));
                        break;
                }
            }
            return strText;
        }
        
        /// <summary>
        /// Checks if the value is null, if so, returns 0, otherwise the original value (Int16).
        /// </summary>
        /// <param name="value">Nullable value</param>
        /// <returns></returns>
        public static Int16 ToInt16(Int16? value)
        {
            if (value == null)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToInt16(value);
            }
        }

        /// <summary>
        /// Checks if the value is String.Empty, if so, returns 0, otherwise the original value (Int16).
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns></returns>
        public static Int16 ToInt16(String value)
        {
            if (value == String.Empty)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToInt16(value);
            }
        }

        /// <summary>
        /// Checks if the object value is Empty, if so, returns 0, otherwise return int value (Int16).
        /// </summary>
        /// <param name="value">object value</param>
        /// <returns></returns>
        public static Int16 ToInt16(object value)
        {
            if (value == null)
            {
                return 0;
            }
            else
            {
                return System.Convert.ToInt16(value);
            }
        }

        /// <summary>
        /// Checks if the int value is Empty, if so, returns null, otherwise return int value(Int16).
        /// </summary>
        /// <param name="value">int value</param>
        /// <returns></returns>
        public static Int16? ToNullableInt16(Int16 value)
        {
            if (value == 0)
            {
                return null;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Checks if the value is String.Empty, if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static Int16? ToNullableInt16(string value)
        {
            if (value == String.Empty)
            {
                return null;
            }
            else
            {
                return System.Convert.ToInt16(value);
            }
        }

        /// <summary>
        /// Checks if the object value is null if so, returns null, otherwise the original value.
        /// </summary>
        /// <param name="value">Value from UI controls</param>
        /// <returns></returns>
        public static Int16? ToNullableInt16(object value)
        {
            if (value == null)
            {
                return null;
            }
            else
            {
                return System.Convert.ToInt16(value);
            }
        }

        /// <summary>
        /// Checks if the byte value is zero, if so, returns null, otherwise return byte value.
        /// </summary>
        /// <param name="value">byte value</param>
        /// <returns></returns>
        public static byte? ToNullableByte(byte value)
        {
            if (value == 0)
            {
                return null;
            }
            else
            {
                return System.Convert.ToByte(value);
            }
        }

        #endregion Functions
    }
}