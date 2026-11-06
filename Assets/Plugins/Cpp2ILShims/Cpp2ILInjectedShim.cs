using System;

namespace Cpp2ILInjected
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public sealed class TokenAttribute : Attribute
    {
        public string Token;
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public sealed class AddressAttribute : Attribute
    {
        public string RVA;
        public string Offset;
        public string Length;
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class FieldOffsetAttribute : Attribute
    {
        public string Offset;
    }

    public static class Cpp2ILHelpers
    {
        public static void NoteDecompilerIssue(string message)
        {
        }

        public static void NoteDecompilerIssue(string message, string details)
        {
        }
    }
}

namespace Cpp2ILInjected.CallAnalysis
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class CallerCountAttribute : Attribute
    {
        public int Count;
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class CallsUnknownMethodsAttribute : Attribute
    {
        public int Count;
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class ContainsUnimplementedInstructionsAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class DeduplicatedMethodAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class CallsAttribute : Attribute
    {
        public Type Type;
        public string Member;
        public Type ReturnType;
        public object[] MemberParameters;
        public object[] MemberTypeParameters;
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class CalledByAttribute : Attribute
    {
        public Type Type;
        public string Member;
        public Type ReturnType;
        public object[] MemberParameters;
        public object[] MemberTypeParameters;
    }
}
