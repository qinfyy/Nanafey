using System.Buffers;

namespace Ellen.Kcp;

public sealed class ByteBuffer : IDisposable
{
    private byte[] _buffer;
    private readonly bool _pooled;
    private readonly int _maximum;
    private int _reader, _writer;
    private bool _disposed;
    private ByteBuffer(int capacity, bool pooled, int maximum)
    {
        if (capacity < 0 || maximum < 1 || capacity > maximum) throw new ArgumentOutOfRangeException(nameof(capacity));
        _pooled = pooled; _maximum = maximum;
        _buffer = pooled ? ArrayPool<byte>.Shared.Rent(Math.Max(1, capacity)) : new byte[Math.Max(1, capacity)];
    }
    public static ByteBuffer Allocate(int capacity, bool fromPool = false, int maximum = 32 * 1024 * 1024) => new(capacity, fromPool, maximum);
    public static ByteBuffer Allocate(byte[] bytes, bool fromPool = false)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        var buffer = Allocate(bytes.Length, fromPool); buffer.WriteBytes(bytes); return buffer;
    }
    public byte[] RawBuffer { get { ObjectDisposedException.ThrowIf(_disposed, this); return _buffer; } }
    public int Capacity => Math.Min(_buffer.Length, _maximum);
    public int ReaderIndex
    {
        get => _reader;
        set { if (value < 0 || value > _writer) throw new ArgumentOutOfRangeException(nameof(value)); _reader = value; }
    }
    public int WriterIndex
    {
        get => _writer;
        set { if (value < _reader || value > Capacity) throw new ArgumentOutOfRangeException(nameof(value)); _writer = value; }
    }
    public int ReadableBytes => _writer - _reader;
    public int WritableBytes => Capacity - _writer;
    public ReadOnlySpan<byte> ReadableSpan => RawBuffer.AsSpan(_reader, ReadableBytes);
    public void Clear() { ObjectDisposedException.ThrowIf(_disposed, this); _reader = _writer = 0; }
    public void TrimReadedBytes()
    {
        ReadableSpan.CopyTo(RawBuffer); _writer -= _reader; _reader = 0;
    }
    public void EnsureWritableBytes(int count)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (count < 0 || count > _maximum - ReadableBytes) throw new InvalidDataException("字节缓冲区超过限制。");
        if (WritableBytes >= count) return;
        if (_reader > 0) TrimReadedBytes();
        if (WritableBytes >= count) return;
        int capacity = (int)Math.Min(_maximum, Math.Max((long)_writer + count, (long)Capacity * 2));
        byte[] next = _pooled ? ArrayPool<byte>.Shared.Rent(capacity) : new byte[capacity];
        ReadableSpan.CopyTo(next);
        if (_pooled) ArrayPool<byte>.Shared.Return(_buffer, clearArray: true);
        _buffer = next;
    }
    public void WriteBytes(byte[] bytes, int index, int count)
    {
        ArgumentNullException.ThrowIfNull(bytes); WriteBytes(bytes.AsSpan(index, count));
    }
    public void WriteBytes(byte[] bytes, int count) => WriteBytes(bytes, 0, count);
    public void WriteBytes(byte[] bytes) => WriteBytes(bytes, 0, bytes.Length);
    public void WriteBytes(ReadOnlySpan<byte> bytes) { EnsureWritableBytes(bytes.Length); bytes.CopyTo(RawBuffer.AsSpan(_writer)); _writer += bytes.Length; }
    public byte[] ReadBytes(int count)
    {
        if (count < 0 || count > ReadableBytes) throw new EndOfStreamException();
        byte[] result = ReadableSpan[..count].ToArray(); _reader += count;
        if (_reader == _writer) Clear();
        return result;
    }
    public byte[] ToArray() => ReadableSpan.ToArray();
    public void Dispose()
    {
        if (_disposed) return;
        if (_pooled) ArrayPool<byte>.Shared.Return(_buffer, clearArray: true);
        _buffer = []; _reader = _writer = 0; _disposed = true;
    }
}
