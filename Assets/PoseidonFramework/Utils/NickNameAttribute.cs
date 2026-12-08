using System;

namespace Framework.Utils
{
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public class NickNameAttribute : Attribute
    {
        public NickNameAttribute(string str)
        {
            MemberStr = str;
        }

        public string MemberStr { get; private set; }
    }
}