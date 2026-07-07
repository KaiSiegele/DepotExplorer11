using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace TestBasics
{
    internal static class Helper
    {
        internal static bool IsInteger(string name, object obj, int compareValue)
        {
            const string method = "IsInteger";
            bool result = false;
            if (CheckValueNotNull(method, name, obj))
            {
                if (obj is Int32 || obj is UInt32)
                {
                    try
                    {
                        int value = Convert.ToInt32(obj);
                        if (compareValue == value)
                        {
                            result = true;
                            TraceResult(method, name, "Input {0} == {1} => OK", value, compareValue);
                        }
                        else
                        {
                            TraceResult(method, name, "Input {0} != {1}", value, compareValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        TraceResult(method, name, ex.Message);
                    }
                }
                else
                {
                    TraceResult(method, name, "Input {0} is {1}", obj, obj.GetType().Name);
                }

            }
            return result;
        }

        internal static bool IsDouble(string name, object obj, double compareValue)
        {
            const string method = "IsDouble";
            bool result = false;
            if (CheckValueNotNull(method, name, obj))
            {
                if (obj is Double)
                {
                    try
                    {
                        double value = Convert.ToDouble(obj);
                        if (Math.Abs(compareValue - value) < 0.001)
                        {
                            result = true;
                            TraceResult(method, name, "Input {0} == {1} => OK", value, compareValue);
                        }
                        else
                        {
                            TraceResult(method, name, "Input {0} != {1}", value, compareValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        TraceResult(method, name, ex.Message);
                    }
                }
                else
                {
                    TraceResult(method, name, "Input {0} is {1}", obj, obj.GetType().Name);
                }

            }
            return result;
        }

        internal static bool IsString(string name, object obj, string compareValue)
        {
            const string method = "IsString";
            bool result = false;
            if (CheckValueNotNull(method, name, obj))
            {
                if (obj is String)
                {
                    string value = obj.ToString();
                    if (value == compareValue)
                    {
                        result = true;
                        TraceResult(method, name, "Input {0} == {1} => OK", value, compareValue);
                    }
                    else
                    {
                        TraceResult(method, name, "Input {0} != {1}", value, compareValue);
                    }
                }
                else
                {
                    TraceResult(method, name, "Input {0} is {1}", obj, obj.GetType().Name);
                }

            }
            return result;
        }

        internal static bool IsDateTime(string name, object obj, DateTime compareValue)
        {
            const string method = "IsDateTime";
            bool result = false;
            if (CheckValueNotNull(method, name, obj))
            {
                if (obj is DateTime)
                {
                    try
                    {
                        DateTime value = Convert.ToDateTime(obj);
                        if (value.Year == compareValue.Year && value.Month == compareValue.Month && value.Day == compareValue.Day)
                        {
                            result = true;
                            TraceResult(method, name, "Input {0} == {1} => OK", value, compareValue);
                        }
                        else
                        {
                            TraceResult(method, name, "Input {0} != {1}", value, compareValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        TraceResult(method, name, ex.Message);
                    }
                }
                else
                {
                    TraceResult(method, name, "Input {0} is {1}", obj, obj.GetType().Name);
                }

            }
            return result;
        }

        internal static bool IsBool(string name, object obj, bool compareValue)
        {
            const string method = "IsBool";
            bool result = false;
            if (CheckValueNotNull(method, name, obj))
            {
                if (obj is bool)
                {
                    try
                    {
                        bool value = Convert.ToBoolean(obj);
                        if (value == compareValue)
                        {
                            result = true;
                            TraceResult(method, name, "Input {0} == {1} => OK", value, compareValue);
                        }
                        else
                        {
                            TraceResult(method, name, "Input {0} != {1}", value, compareValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        TraceResult(method, name, ex.Message);
                    }
                }
                else
                {
                    TraceResult(method, name, "Input {0} is {1}", obj, obj.GetType().Name);
                }
            }
            return result;
        }

        internal static bool IsEnum<T>(string name, object obj, T compareValue) where T : struct
        {
            bool result = false;
            string method = string.Format("IsEnum<{0}>", typeof(T).Name);
            if (CheckValueNotNull(method, name, obj))
            {
                if (obj is T)
                {
                    if (compareValue.Equals(obj))
                    {
                        result = true;
                        TraceResult(method, name, "Input {0} == {1} => OK", obj.ToString(), compareValue.ToString());
                    }
                    else
                    {
                        TraceResult(method, name, "Input {0} != {1}", obj.ToString(), compareValue.ToString());
                    }
                }
            }
            return result;
        }

        private static bool CheckValueNotNull(string method, string name, object obj)
        {
            if (obj == null)
            {
                TraceResult(method, name, "Input is null");
                return false;
            }
            else
            {
                return true;
            }
        }

        private static void TraceResult(string method, string name, string format, params object[] args)
        {
            string message;
            try
            {
                message = string.Format(format, args);
            }
            catch (Exception)
            {
                message = "???";
            }
            Debug.WriteLine("{0}({1}): {2}", method, name, message);
        }
    }
}
