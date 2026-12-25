using System;
using System.IO;
using System.Linq;
using RimeLib.IO;
using RimeLib.Utils;

namespace RimeLib.Audio;

/// <summary>Interleaved 16-bit samples, with the part of them that repeats when the file marks one.</summary>
public sealed record Recording(int Channels, int SampleRate, short[] Samples)
{
	/// <summary>The first sample of the repeating part and the one after its last.</summary>
	public (int Start, int End)? Loop { get; init; }

	public int Length => Samples.Length / Channels;
	public double Seconds => (double)Length / SampleRate;

	/// <summary>Reads a WAV file with 8, 16, 24 or 32-bit samples or 32-bit floats. Throws InvalidDataException for any other.</summary>
	public static Recording FromWave(Stream p_Stream)
	{
		using var s_Reader = new RimeReader(p_Stream);
		var s_File = new RiffFile();
		try
		{
			s_File.Deserialize(s_Reader);
		}
		catch (Exception s_Exception)
		{
			throw new InvalidDataException("This is not a WAV file, or it is damaged.", s_Exception);
		}

		var s_Format = s_File.Chunks.FirstOrDefault(p_C => p_C.TagStr == "fmt ")?.Data;
		var s_Data = s_File.Chunks.FirstOrDefault(p_C => p_C.TagStr == "data")?.Data;
		if (s_File.TypeStr != "WAVE" || s_Format is not { Length: >= 16 } || s_Data == null)
			throw new InvalidDataException("This is not a WAV file, or it is damaged.");

		var s_Type = (WaveFile.AudioFormat.AudioFormatType)BitConverter.ToUInt16(s_Format, 0);
		if (s_Type == WaveFile.AudioFormat.AudioFormatType.Extensible && s_Format.Length >= 40)
			s_Type = (WaveFile.AudioFormat.AudioFormatType)BitConverter.ToUInt16(s_Format, 24);

		int s_Channels = BitConverter.ToUInt16(s_Format, 2);
		var s_Rate = BitConverter.ToInt32(s_Format, 4);
		int s_Bits = BitConverter.ToUInt16(s_Format, 14);

		Func<int, float>? s_Sample = (s_Type, s_Bits) switch
		{
			(WaveFile.AudioFormat.AudioFormatType.Ms_PCM, 8) => p_At => (s_Data[p_At] - 128) / 128f,
			(WaveFile.AudioFormat.AudioFormatType.Ms_PCM, 16) => p_At => BitConverter.ToInt16(s_Data, p_At) / 32768f,
			(WaveFile.AudioFormat.AudioFormatType.Ms_PCM, 24) => p_At => (s_Data[p_At] << 8 | s_Data[p_At + 1] << 16 | s_Data[p_At + 2] << 24) / 2147483648f,
			(WaveFile.AudioFormat.AudioFormatType.Ms_PCM, 32) => p_At => BitConverter.ToInt32(s_Data, p_At) / 2147483648f,
			(WaveFile.AudioFormat.AudioFormatType.Ms_IEEE_float, 32) => p_At => BitConverter.ToSingle(s_Data, p_At),
			_ => null
		};
		if (s_Sample == null)
			throw new InvalidDataException("Save the WAV file with uncompressed 16 or 24-bit samples.");
		if (s_Channels is < 1 or > 2)
			throw new InvalidDataException("The WAV file has more than two channels. Save it as mono or stereo.");
		if (s_Rate is < 8000 or > 96000)
			throw new InvalidDataException("Save the WAV file with a sample rate between 8000 and 96000 Hz.");

		var s_Size = s_Bits / 8;
		var s_Samples = new short[s_Data.Length / (s_Size * s_Channels) * s_Channels];
		if (s_Samples.Length == 0)
			throw new InvalidDataException("The WAV file has no sound in it.");
		for (var i = 0; i < s_Samples.Length; i++)
			s_Samples[i] = ToShort(s_Sample(i * s_Size));

		var s_Recording = new Recording(s_Channels, s_Rate, s_Samples);
		return s_Recording with { Loop = ReadLoop(s_File, s_Recording.Length) };
	}

	/// <summary>The first loop of the sampler chunk, which audio editors write for a marked loop.</summary>
	static (int, int)? ReadLoop(RiffFile p_File, int p_Length)
	{
		if (p_File.Chunks.FirstOrDefault(p_C => p_C.TagStr == "smpl")?.Data is not { Length: >= 60 } s_Sampler || BitConverter.ToUInt32(s_Sampler, 28) == 0)
			return null;

		// The end is the last sample played.
		long s_Start = BitConverter.ToUInt32(s_Sampler, 44), s_End = BitConverter.ToUInt32(s_Sampler, 48) + 1L;
		return s_Start < s_End && s_End <= p_Length ? ((int)s_Start, (int)s_End) : null;
	}

	/// <summary>Writes a WAV file with 16-bit samples, which <see cref="FromWave"/> reads back with its loop.</summary>
	public void ToWave(Stream p_Stream)
	{
		var s_File = new RiffFile { TypeStr = "WAVE" };
		s_File.Add("fmt ", Bytes(p_Writer =>
		{
			p_Writer.Write((ushort)WaveFile.AudioFormat.AudioFormatType.Ms_PCM);
			p_Writer.Write((ushort)Channels);
			p_Writer.Write(SampleRate);
			p_Writer.Write(SampleRate * Channels * sizeof(short));
			p_Writer.Write((ushort)(Channels * sizeof(short)));
			p_Writer.Write((ushort)16);
		}));
		s_File.Add("data", Bytes(p_Writer =>
		{
			foreach (var s_Sample in Samples)
				p_Writer.Write(s_Sample);
		}));
		if (Loop is var (s_Start, s_End))
			s_File.Add("smpl", Bytes(p_Writer =>
			{
				// The duration of a sample in nanoseconds, middle C as the note and one loop.
				foreach (var s_Value in new[] { 0, 0, 1_000_000_000 / SampleRate, 60, 0, 0, 0, 1, 0 })
					p_Writer.Write(s_Value);
				// A forward loop up to its last sample, without a fraction or an end.
				foreach (var s_Value in new[] { 0, 0, s_Start, s_End - 1, 0, 0 })
					p_Writer.Write(s_Value);
			}));

		s_File.Serialize(new RimeWriter(p_Stream));
	}

	static byte[] Bytes(Action<RimeWriter> p_Write)
	{
		using var s_Stream = new MemoryStream();
		using var s_Writer = new RimeWriter(s_Stream);
		p_Write(s_Writer);
		s_Writer.Flush();
		return s_Stream.ToArray();
	}

	/// <summary>The recording as mono or stereo.</summary>
	public Recording WithChannels(int p_Channels)
	{
		if (p_Channels == Channels)
			return this;

		var s_Samples = new short[Length * p_Channels];
		for (var i = 0; i < Length; i++)
		{
			if (p_Channels == 1)
				s_Samples[i] = (short)((Samples[i * 2] + Samples[i * 2 + 1]) / 2);
			else
				s_Samples[i * 2] = s_Samples[i * 2 + 1] = Samples[i];
		}
		return this with { Channels = p_Channels, Samples = s_Samples };
	}

	public Recording Part(int p_Start, int p_End) => new(Channels, SampleRate, Samples[(p_Start * Channels)..(p_End * Channels)]);

	internal static short ToShort(float p_Sample) => (short)System.Math.Clamp(MathF.Round(p_Sample * 32768f), short.MinValue, short.MaxValue);
}
