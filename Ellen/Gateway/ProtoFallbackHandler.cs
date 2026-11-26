using System.Collections.Frozen;
using Ellen.Proto;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Ellen.Gateway;

internal static class ProtoFallbackHandler
{
    private static readonly FrozenDictionary<string, MessageDescriptor> Messages = StarRailReflection.Descriptor.MessageTypes.ToFrozenDictionary(message => message.Name);
    private static readonly FrozenDictionary<ushort, (CmdIds Id, MessageDescriptor Descriptor)> Responses = CreateResponses();
    private static FrozenDictionary<ushort, (CmdIds Id, MessageDescriptor Descriptor)> CreateResponses()
    {
        Dictionary<ushort, (CmdIds, MessageDescriptor)> responses = [];
        foreach (var command in Enum.GetValues<CmdIds>())
        {
            string name = command.ToString();
            if (!name.EndsWith("CsReq", StringComparison.Ordinal)) continue;
            string responseName = name[..^5] + "ScRsp";
            if (Enum.TryParse<CmdIds>(responseName, out var responseId) && responseId != CmdIds.None && Messages.TryGetValue(responseName, out var descriptor))
                responses[(ushort)command] = (responseId, descriptor);
        }
        return responses.ToFrozenDictionary();
    }
    internal static bool CanReply(ushort request) => Responses.TryGetValue(request, out var response) && !response.Descriptor.Name.Contains("Tutorial", StringComparison.Ordinal);
    internal static bool TryEmpty(ushort request, out CmdIds responseId, out IMessage? response)
    {
        responseId = CmdIds.None; response = null;
        if (!CanReply(request)) return false;
        var entry = Responses[request]; responseId = entry.Id; response = entry.Descriptor.Parser.ParseFrom(Array.Empty<byte>());
        return true;
    }
    internal static bool TryError(ushort request, uint code, out CmdIds responseId, out IMessage? response)
    {
        responseId = CmdIds.None; response = null;
        if (!Responses.TryGetValue(request, out var entry)) return false;
        responseId = entry.Id; var descriptor = entry.Descriptor;
        var field = descriptor.FindFieldByName("retcode");
        if (field is null) return false;
        response = descriptor.Parser.ParseFrom(Array.Empty<byte>());
        if (field.FieldType == FieldType.UInt32) field.Accessor.SetValue(response, code);
        else if (field.FieldType == FieldType.Int32) field.Accessor.SetValue(response, checked((int)code));
        else { response = null; return false; }
        return true;
    }
}
