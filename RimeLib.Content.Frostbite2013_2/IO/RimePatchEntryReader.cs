using System.Diagnostics;
using System.Net;
using RimeLib.Content.Frostbite2013_2.Frostbite.Patch;
using RimeLib.Frostbite.Codec;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2013_2.IO;

/// <summary>
/// Where each part of a patched bundle's entries comes from. Finding it out walks the whole bundle, so what reads the
/// entries one by one shares it.
/// </summary>
/// <param name="Offset">Where the entries start in the patched bundle.</param>
/// <param name="PatchOffset">Where their patch starts in the bundle's patch.</param>
internal sealed record PatchedEntryLayout(List<RimePatchEntryReader.PatchOp<PatchEntryOperation>> Operations, long Length, long Offset, long PatchOffset, long PatchSize);

public class RimePatchEntryReader : RimeReader
{
    internal class PatchOp<T>
    {

        public T Patch { get; set; }
        public long PatchDataOffset { get; set; }
        public long BaseDataOffset { get; set; }
        public long FileOffset { get; set; }


        public long DataLength { get; set; } = -1;


        public List<KeyValuePair<long, long>>? PatchPositions { get; set; } = null;
    }
    
    public override long Position => m_CurrentPosition;
    public override long Length => m_Length;

    private long m_CurrentPosition = 0;
    private long m_Length;

    
    
    
    
    private RimeReader BaseReader { get; set; }
    private RimeReader PatchReader { get; set; }
    
    
    //private readonly RimePatchReader m_PatchReaders;

    //private RimeReader BaseReader => m_PatchReaders.BaseReader;
    //private RimeReader PatchReader => m_PatchReaders.PatchReader;
    
    
    private readonly bool m_InternalDispose;

    private readonly List<PatchOp<PatchEntryOperation>> m_EntryPatches = new();
    private uint m_CurrentPatchIndex = 0;

    // The operation read last and its output: small reads come one after another from the same one.
    private PatchOp<PatchEntryOperation>? m_DecodedPatch;
    private byte[] m_Decoded = [];
    

    public RimePatchEntryReader(RimePatchReader p_PatchReader, bool p_ShouldDispose = true)
        : this(p_PatchReader.BaseReader, p_PatchReader.PatchReader, p_PatchReader.PatchHeader.EntryPatchSize)
    {
    }
    
    public RimePatchEntryReader(RimeReader p_BaseReader, RimeReader p_PatchReader, long p_PatchSize, bool p_ShouldDispose = true)
        : this(p_BaseReader, new LimitedRimeReader(p_PatchReader, p_PatchSize))
    {
    }
    public RimePatchEntryReader(RimeReader p_BaseReader, RimeReader p_PatchReader, bool p_ShouldDispose = true)
        : base(new MemoryStream(), p_BaseReader.Endianness)
    {
        m_InternalDispose = p_ShouldDispose;

        BaseReader = p_BaseReader;
        PatchReader = p_PatchReader;
        
        
        m_Length = 0;

        
        
        ReadEntries();
    }

    /// <summary>Opens the entries of a bundle and its patch, both at their start, by what an earlier reader found out about them.</summary>
    internal RimePatchEntryReader(RimeReader p_BaseReader, RimeReader p_PatchReader, PatchedEntryLayout p_Layout)
        : base(new MemoryStream(), p_BaseReader.Endianness)
    {
        m_InternalDispose = true;

        p_PatchReader.Seek(p_Layout.PatchOffset, SeekOrigin.Begin);
        BaseReader = p_BaseReader;
        PatchReader = new LimitedRimeReader(p_PatchReader, p_Layout.PatchSize);

        m_EntryPatches = p_Layout.Operations;
        m_Length = p_Layout.Length;
    }

    internal List<PatchOp<PatchEntryOperation>> Operations => m_EntryPatches;

    public override void Dispose()
    {
        base.Dispose();

        if (!m_InternalDispose) 
            return;

        BaseReader.Dispose();
        PatchReader.Dispose();
    }

    private void ReadEntries()
    {
        
        if (PatchReader.Length < 4)
            throw new InvalidDataException("Entry patch size cant be below 4. cant read operation!");


        //var s_PatchDataBegin = PatchReader.Position;
        //long s_BaseStreamOffset = BaseReader.Position;
        long s_OutFilePosition = 0;
        
        while (PatchReader.Position < PatchReader.Length)
        {
            var s_Operation = new PatchEntryOperation(PatchReader);
            
            // flatten some operations, and 
            switch (s_Operation.OperationType)
            {
                case PatchEntryOpType.None:
                {
                    for (var i = 0; i < s_Operation.OperationLength; i++)
                    {
                        var s_Patch = new PatchOp<PatchEntryOperation>()
                        {
                            Patch = s_Operation,

                            // Patch data position.
                            PatchDataOffset = PatchReader.Position,
                            BaseDataOffset = BaseReader.Position,

                            // Output position of file.
                            FileOffset = s_OutFilePosition
                        };

                        var s_PatchCodecReader = new CodecRimeReader(BaseReader, p_SegmentCount: 1);
                        s_OutFilePosition += s_PatchCodecReader.Length;

                        s_Patch.DataLength = s_OutFilePosition - s_Patch.FileOffset;
                        m_EntryPatches.Add(s_Patch);
                    }
                    break;
                }
                case PatchEntryOpType.Remove:
                {
                    // Skip a block
                    for (var i = 0; i < s_Operation.OperationLength; i++)
                        new CodecRimeReader(BaseReader, p_SegmentCount: 1);

                    break;
                }
                case PatchEntryOpType.New:
                {
                    for (var i = 0; i < s_Operation.OperationLength; i++)
                    {
                        var s_Patch = new PatchOp<PatchEntryOperation>()
                        {
                            Patch = s_Operation,

                            // Patch data position.
                            PatchDataOffset = PatchReader.Position,
                            BaseDataOffset = BaseReader.Position,

                            // Output position of file.
                            FileOffset = s_OutFilePosition
                        };


                        var s_PatchCodecReader = new CodecRimeReader(PatchReader, p_SegmentCount: 1);
                        s_OutFilePosition += s_PatchCodecReader.Length;

                        s_Patch.DataLength = s_OutFilePosition - s_Patch.FileOffset;
                        m_EntryPatches.Add(s_Patch);
                    }

                    break;
                }
                case PatchEntryOpType.CompressedSegment:
                {
                    var s_Patch = new PatchOp<PatchEntryOperation>()
                    {
                        Patch = s_Operation,

                        // Patch data position.
                        BaseDataOffset = BaseReader.Position,
                        PatchDataOffset = PatchReader.Position,
                            
                        // Output position of file.
                        FileOffset = s_OutFilePosition,
                        
                    };
                    
                    var s_BaseCompressedData = new CodecRimeReader(BaseReader, p_SegmentCount: 1);
                    long s_CurrentCompressedOffset = 0;
                    
                    
                    for (var i = 0; i < s_Operation.OperationLength; i++)
                    {
                        var s_Segment = new PatchCompressedSegment(PatchReader);

                        var s_PatchedBlock = new CodecRimeReader(PatchReader, p_SegmentCount: 1);
                        
                        if (s_Segment.UncompressedOffset < s_CurrentCompressedOffset)
                            throw new InvalidDataException();
                        if (s_Segment.UncompressedOffset > s_BaseCompressedData.Length)
                            throw new InvalidDataException();
                        
                        // assumes segments are sorted
                        // get delta from current block to last position in base file should already be written. (PatchCompressedSegment should be sorted).
                        var s_CompressedReadSize = s_Segment.UncompressedOffset - s_CurrentCompressedOffset;
                        s_OutFilePosition += s_CompressedReadSize;
                        s_CurrentCompressedOffset += s_CompressedReadSize;

                        // add patched block
                        s_OutFilePosition += s_PatchedBlock.Length;
                        
                        // skip replaced size in base data.
                        s_CurrentCompressedOffset += s_Segment.UncompressedSize;
                    }
                    
                    
                    if (s_CurrentCompressedOffset < s_BaseCompressedData.Length)
                        s_OutFilePosition += s_BaseCompressedData.Length - s_CurrentCompressedOffset;

                    s_Patch.DataLength = s_OutFilePosition - s_Patch.FileOffset;
                    m_EntryPatches.Add(s_Patch);
                    break;
                }
                case PatchEntryOpType.DecompressedSegment:
                {
                    //where tf is this in fb?
                    // commands are read from fb::turboMuxGetSegmentData
                    
                    var s_Patch = new PatchOp<PatchEntryOperation>()
                    {
                        Patch = s_Operation,

                        // Patch data position.
                        BaseDataOffset = BaseReader.Position,
                        PatchDataOffset = PatchReader.Position,
                        
                        // Output position of file.
                        FileOffset = s_OutFilePosition,
                    };
                    
                    
                    var s_BaseCompressedData = new CodecRimeReader(BaseReader, p_SegmentCount: 1);
                    var s_PatchedSegmentLength = PatchReader.ReadUInt16() + 1;
                    
                    
                    long s_CurrentBaseBlockOffset = 0;
                    //long s_SegmentReadOffset = 0;
                   
                    // +2 to offset for short above
                    while(( PatchReader.Position - (s_Patch.PatchDataOffset+2)) < s_Operation.OperationLength)
                    {
                        var s_Segment = new PatchDecompressedSegment(PatchReader);
                        
                        if (s_Segment.BaseDataPosition < s_CurrentBaseBlockOffset)
                            throw new InvalidDataException();
                        if (s_Segment.BaseDataPosition > s_BaseCompressedData.Length)
                            throw new InvalidDataException();
                        
                        // assumes segments are sorted
                        // get delta from current block to last position in base file should already be written. (PatchCompressedSegment should be sorted).
                        var s_CompressedReadSize = s_Segment.BaseDataPosition - s_CurrentBaseBlockOffset;
                        
                        s_OutFilePosition += s_CompressedReadSize;
                        s_CurrentBaseBlockOffset += s_CompressedReadSize;

                        // add patched block
                        PatchReader.Seek(s_Segment.PatchSize, SeekOrigin.Current);
                        s_OutFilePosition += s_Segment.PatchSize;
                        
                        // skip replace size in base data.
                        s_CurrentBaseBlockOffset += s_Segment.BaseSkip;
                    }

        
                    //var s_EndLeftData = s_PatchedSegmentLength - (s_OutFilePosition - s_Patch.FileOffset);
                    //if (s_EndLeftData > 0)
                    //    s_OutFilePosition += s_EndLeftData;
                    
                    var s_EndLeftDataPatch = s_PatchedSegmentLength - (s_OutFilePosition - s_Patch.FileOffset);
                    
                    var s_EndLeftData = s_BaseCompressedData.Length - s_CurrentBaseBlockOffset;
                    if (s_EndLeftData > 0)
                        s_OutFilePosition += s_EndLeftData;

                    s_Patch.DataLength = s_OutFilePosition - s_Patch.FileOffset;
                    m_EntryPatches.Add(s_Patch);
                    
                    break;
                }
                
            }
        }

        if (PatchReader.Position != PatchReader.Length)
            throw new InvalidDataException();
        
        
        // There is data at the end of patch data. add operation none for theese untill file is fully read.
        while (BaseReader.Position < BaseReader.Length)
        {
            var s_Patch = new PatchOp<PatchEntryOperation>()
            {
                Patch = new PatchEntryOperation()
                {
                    OperationType = PatchEntryOpType.None,
                    OperationLength = 1,
                },

                // Patch data position.
                PatchDataOffset = PatchReader.Position,
                BaseDataOffset = BaseReader.Position,

                // Output position of file.
                FileOffset = s_OutFilePosition
            };

            var s_PatchCodecReader = new CodecRimeReader(BaseReader, p_SegmentCount: 1);
            s_OutFilePosition += s_PatchCodecReader.Length;

            s_Patch.DataLength = s_OutFilePosition - s_Patch.FileOffset;
            m_EntryPatches.Add(s_Patch);
        }
        
        
        m_Length = s_OutFilePosition;
    }

    public override long Seek(long p_Offset, SeekOrigin p_Origin)
    {
        CheckDisposed();

        if (p_Origin == SeekOrigin.Current)
        {
            p_Offset = m_CurrentPosition + p_Offset;
            p_Origin = SeekOrigin.Begin;
        }

        if (p_Origin == SeekOrigin.Begin)
        {
            if (p_Offset > Length)
                throw new IOException("Seeked beyond end!");

            if (p_Offset == Length)
            {
                m_CurrentPatchIndex = (uint) m_EntryPatches.Count;
                m_CurrentPosition = p_Offset;

                return Position;
            }
            
            // The patches cover the output in order and without gaps, so the one holding the offset is the last that starts
            // at or before it.
            var s_ResultIndex = -1;
            var s_Low = 0;
            var s_High = m_EntryPatches.Count - 1;

            while (s_Low <= s_High)
            {
                var s_Middle = s_Low + (s_High - s_Low) / 2;

                if (m_EntryPatches[s_Middle].FileOffset <= p_Offset)
                {
                    s_ResultIndex = s_Middle;
                    s_Low = s_Middle + 1;
                }
                else
                {
                    s_High = s_Middle - 1;
                }
            }

            if (s_ResultIndex == -1 || p_Offset >= m_EntryPatches[s_ResultIndex].FileOffset + m_EntryPatches[s_ResultIndex].DataLength)
                throw new Exception("Could not find patch that includes this offset...");

            m_CurrentPatchIndex = (uint)s_ResultIndex;
            m_CurrentPosition = p_Offset;

            return Position;
        }

        throw new Exception("Wtf");
    }

    protected override int ReadInternal(byte[] p_Data, int p_Index, int p_Count)
    {
        CheckDisposed();

        var s_Remaining = p_Count;

        while (s_Remaining > 0 && m_CurrentPatchIndex < m_EntryPatches.Count)
        {
            var s_Patch = m_EntryPatches[(int) m_CurrentPatchIndex];
            var s_OffsetInPatch = m_CurrentPosition - s_Patch.FileOffset;

            if (s_OffsetInPatch >= s_Patch.DataLength)
            {
                m_CurrentPatchIndex++;
                continue;
            }

            if (m_DecodedPatch != s_Patch)
            {
                m_Decoded = Decode(s_Patch);
                m_DecodedPatch = s_Patch;
            }

            var s_ReadSize = (int) System.Math.Min(s_Remaining, s_Patch.DataLength - s_OffsetInPatch);
            Array.Copy(m_Decoded, s_OffsetInPatch, p_Data, p_Index + (p_Count - s_Remaining), s_ReadSize);

            s_Remaining -= s_ReadSize;
            m_CurrentPosition += s_ReadSize;
        }

        return p_Count - s_Remaining;
    }

    /// <summary>The whole output of one operation.</summary>
    private byte[] Decode(PatchOp<PatchEntryOperation> p_Patch)
    {
        BaseReader.Seek(p_Patch.BaseDataOffset, SeekOrigin.Begin);
        PatchReader.Seek(p_Patch.PatchDataOffset, SeekOrigin.Begin);

        switch (p_Patch.Patch.OperationType)
        {
            case PatchEntryOpType.None:
                return DecodeSegment(BaseReader);

            case PatchEntryOpType.New:
                return DecodeSegment(PatchReader);

            case PatchEntryOpType.CompressedSegment:
            {
                var s_Base = DecodeSegment(BaseReader);
                var s_Output = new MemoryStream(new byte[p_Patch.DataLength]);
                var s_BaseOffset = 0;

                for (var i = 0; i < p_Patch.Patch.OperationLength; i++)
                {
                    var s_Segment = new PatchCompressedSegment(PatchReader);

                    s_Output.Write(s_Base, s_BaseOffset, s_Segment.UncompressedOffset - s_BaseOffset);
                    s_Output.Write(DecodeSegment(PatchReader));

                    s_BaseOffset = s_Segment.UncompressedOffset + s_Segment.UncompressedSize;
                }

                return Finish(s_Output, s_Base, s_BaseOffset);
            }

            case PatchEntryOpType.DecompressedSegment:
            {
                var s_Base = DecodeSegment(BaseReader);
                var s_Output = new MemoryStream(new byte[p_Patch.DataLength]);
                var s_BaseOffset = 0;

                // The size of the patched segment, which its parts give as well.
                PatchReader.ReadUInt16();

                var s_End = PatchReader.Position + p_Patch.Patch.OperationLength;
                while (PatchReader.Position < s_End)
                {
                    var s_Segment = new PatchDecompressedSegment(PatchReader);

                    s_Output.Write(s_Base, s_BaseOffset, s_Segment.BaseDataPosition - s_BaseOffset);
                    s_Output.Write(PatchReader.ReadBytes(s_Segment.PatchSize));

                    s_BaseOffset = s_Segment.BaseDataPosition + s_Segment.BaseSkip;
                }

                return Finish(s_Output, s_Base, s_BaseOffset);
            }

            default:
                throw new InvalidDataException($"A {p_Patch.Patch.OperationType} operation has no output.");
        }
    }

    /// <summary>Adds what is left of the base segment, which can be nothing, and returns the output.</summary>
    private static byte[] Finish(MemoryStream p_Output, byte[] p_Base, int p_BaseOffset)
    {
        if (p_BaseOffset < p_Base.Length)
            p_Output.Write(p_Base, p_BaseOffset, p_Base.Length - p_BaseOffset);

        return p_Output.ToArray();
    }

    private static byte[] DecodeSegment(RimeReader p_Reader)
    {
        var s_Segment = new CodecRimeReader(p_Reader, p_SegmentCount: 1);
        return s_Segment.ReadBytes((int) s_Segment.Length);
    }
}
