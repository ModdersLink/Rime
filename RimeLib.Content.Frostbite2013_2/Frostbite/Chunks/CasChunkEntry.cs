using RimeLib.Content.Frostbite2013_2.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2013_2.Frostbite.Chunks;

class CasChunkEntry : ChunkEntry
{
	public Sha1 Hash { get; set; }

	public Catalog ContainedCatalog { get; set; }

	public CasChunkEntry(GUID p_Id, Sha1 p_Hash, Catalog p_Catalog) : 
		base(p_Id)
	{
		Hash = p_Hash;
		ContainedCatalog = p_Catalog;
	}

	public override RimeReader GetReader()
	{
		var s_Reader = ContainedCatalog.ReadEntry(Hash);

		// Always codec blocks, uncompressed ones when the guid doesn't carry the compression flag.
		s_Reader = new CodecRimeReader(s_Reader);
		return new LimitedRimeReader(s_Reader, s_Reader.Length);
	}

	public override RimeReader GetStoredReader() => ContainedCatalog.ReadEntry(Hash);

	public override long GetSize()
	{
		using var s_Reader = GetReader();
		return s_Reader.Length;
	}

	/// <summary>None: the hash is of the stored blocks, not of what is read.</summary>
	public override Sha1? GetSha1() => null;
}