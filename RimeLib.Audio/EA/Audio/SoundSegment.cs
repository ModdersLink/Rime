using System;
using System.IO;
using RimeLib.Audio.EA.Audio.Format1;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Audio.EA.Audio;

/// <summary>One segment of a sound wave's chunk: a header block, data blocks and an end block.</summary>
public static class SoundSegment
{
	// The number of samples in a data block of the game's own waves.
	const int c_BlockSamples = 9728;
	const int c_ChunkHeaderSize = 4;
	const int c_XasBlockSamples = 128;

	/// <summary>Writes the samples as 16-bit PCM, which the engine plays without a decoder of its own.</summary>
	public static byte[] Encode(Recording p_Recording)
	{
		using var s_Stream = new MemoryStream();
		using var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian);

		new SndPlayerAssetHeader
		{
			Decoder = SndPlayerCodec.Pcm16Big,
			PlayType = SndPlayerPlayType.Stream,
			NumChannels = (uint)p_Recording.Channels,
			SampleRate = (uint)p_Recording.SampleRate,
			NumSamples = (uint)p_Recording.Length
		}.Serialize(out var s_Header);
		new ChunkHeader { Type = ChunkType.Header, TotalSize = (uint)(c_ChunkHeaderSize + s_Header!.Length) }.Serialize(s_Writer);
		s_Writer.Write(s_Header);

		for (var s_Start = 0; s_Start < p_Recording.Length; s_Start += c_BlockSamples)
		{
			var s_Block = p_Recording.Part(s_Start, System.Math.Min(s_Start + c_BlockSamples, p_Recording.Length));
			new ChunkHeader { Type = ChunkType.Data, TotalSize = (uint)(c_ChunkHeaderSize + sizeof(uint) + s_Block.Samples.Length * sizeof(short)) }.Serialize(s_Writer);
			s_Writer.Write((uint)s_Block.Length);
			foreach (var s_Sample in s_Block.Samples)
				s_Writer.Write(s_Sample);
		}

		new ChunkHeader { Type = ChunkType.End, TotalSize = c_ChunkHeaderSize }.Serialize(s_Writer);
		return s_Stream.ToArray();
	}

	/// <summary>Reads a segment of 16-bit PCM or XAS, which are the codecs that Rime can decode.</summary>
	public static Recording Decode(byte[] p_Segment)
	{
		using var s_Reader = new RimeReader(new MemoryStream(p_Segment), Endianness.BigEndian);

		SndPlayerAssetHeader? s_Header = null;
		short[] s_Samples = [];
		var s_At = 0;
		while (true)
		{
			var s_Chunk = new ChunkHeader(s_Reader);
			if (s_Chunk.Type == ChunkType.End)
				break;

			var s_Data = s_Reader.ReadBytes((int)s_Chunk.SizeWithoutHeader);
			if (s_Chunk.Type == ChunkType.Header)
			{
				s_Header = new SndPlayerAssetHeader(new RimeReader(new MemoryStream(s_Data)));
				s_Samples = new short[s_Header.NumSamples * s_Header.NumChannels];
			}
			else if (s_Chunk.Type == ChunkType.Data && s_Header != null)
			{
				s_At += DecodeBlock(s_Header, s_Data, s_Samples, s_At);
			}
			else
			{
				throw new InvalidDataException($"A sound segment has an unknown block {s_Chunk.Type}.");
			}
		}

		if (s_Header == null || s_At * s_Header.NumChannels != s_Samples.Length)
			throw new InvalidDataException("A sound segment does not have the samples its header says.");
		return new Recording((int)s_Header.NumChannels, (int)s_Header.SampleRate, s_Samples);
	}

	/// <summary>Decodes one data block to <paramref name="p_Samples"/> from sample <paramref name="p_At"/>. Returns its sample count.</summary>
	static int DecodeBlock(SndPlayerAssetHeader p_Header, byte[] p_Data, short[] p_Samples, int p_At)
	{
		var s_Channels = (int)p_Header.NumChannels;
		using var s_Reader = new RimeReader(new MemoryStream(p_Data), Endianness.BigEndian);
		var s_Count = (int)s_Reader.ReadUInt32();

		if (s_Count > p_Samples.Length / s_Channels - p_At)
			throw new InvalidDataException("A sound segment has more samples than its header says.");

		switch (p_Header.Decoder)
		{
			case SndPlayerCodec.Pcm16Big:
				for (var i = 0; i < s_Count * s_Channels; i++)
					p_Samples[p_At * s_Channels + i] = s_Reader.ReadInt16();
				break;

			case SndPlayerCodec.XaSeekable1:
				// Each channel has its own blocks in turn. The last ones are filled up to their full length.
				for (var s_Start = 0; s_Start < s_Count; s_Start += c_XasBlockSamples)
				for (var s_Channel = 0; s_Channel < s_Channels; s_Channel++)
				{
					var s_Block = Xas1.DecodeChannel(s_Reader);
					for (var i = 0; i < System.Math.Min(c_XasBlockSamples, s_Count - s_Start); i++)
						p_Samples[(p_At + s_Start + i) * s_Channels + s_Channel] = Recording.ToShort(s_Block[i]);
				}
				break;

			default:
				throw new InvalidDataException($"Cannot decode {p_Header.Decoder} sound.");
		}

		return s_Count;
	}
}
