using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Extensions
{
    internal static class TypeExtensions
    {

        public static MethodInfo GetMethodFromBase(this Type t, string name, BindingFlags flags, params Type[] types)
        {
            var m = t.GetMethod(name, flags, types);
            if (m != null)
            {
                return m;
            }

            if(t.BaseType is null)
            {
                return null;
            }

            return GetMethodFromBase(t.BaseType, name, flags, types);
        }

        public static PropertyInfo GetPropertyFromBase(this Type t, string name, BindingFlags flags)
        {
            var p = t.GetProperty(name, flags);
            if (p != null)
            {
                return p;
            }

            if (t.BaseType is null)
            {
                return null;
            }

            return GetPropertyFromBase(t.BaseType, name, flags);
        }
    }
}
