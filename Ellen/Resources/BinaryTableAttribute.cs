namespace Ellen.Resources;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class BinaryTableAttribute : Attribute
{
    public string NativeType { get; set; } = "";
    public bool Verified { get; set; }
    public string UnavailableReason { get; set; } = "尚未完成真实 bytes 验证";
}
