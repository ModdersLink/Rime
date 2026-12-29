///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SoundWaveVariation, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoundWaveVariation :
		IDataContainer
	{
		/// <summary>
		/// The type of SoundWaveVariation.ChunkIndex, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// sbyte: 'Int8' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union ChunkIndexUnion(byte, sbyte);

		/// <summary>
		/// The type of SoundWaveVariation.FirstLoopSegmentIndex, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// sbyte: 'Int8' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union FirstLoopSegmentIndexUnion(byte, sbyte);

		/// <summary>
		/// The type of SoundWaveVariation.LastLoopSegmentIndex, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// sbyte: 'Int8' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union LastLoopSegmentIndexUnion(byte, sbyte);

		/// <remarks>
		/// Subtitles: 'SoundWaveSubtitle[]' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ISoundWaveSubtitle> Subtitles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Segments: 'SoundWaveVariationSegment[]' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ISoundWaveVariationSegment> Segments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistentDataSize: 'UInt32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint PersistentDataSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'UInt8' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 100 in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		byte Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkIndex: 'UInt8' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 'Int8' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ChunkIndexUnion ChunkIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstLoopSegmentIndex: 'UInt8' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 'Int8' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		FirstLoopSegmentIndexUnion FirstLoopSegmentIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastLoopSegmentIndex: 'UInt8' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 'Int8' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		LastLoopSegmentIndexUnion LastLoopSegmentIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Markers: 'SoundWaveVariationMarkerInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISoundWaveVariationMarkerInfo> Markers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Regions: 'SoundWaveVariationRegionInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISoundWaveVariationRegionInfo> Regions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeekTablesSize: 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint SeekTablesSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShortNameHash: 'UInt32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		uint ShortNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
