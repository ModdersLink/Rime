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
	/// PayloadEntry, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPayloadEntry
	{
		/// <remarks>
		/// CreatureLinks: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> CreatureLinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityTags: 'EntityTagList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: null } in Morrison.<br/>
		/// </remarks>
		IEntityTagList EntityTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureEntryProvider: 'CreatureEntryProviderBase' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICreatureEntryProviderBase? CreatureEntryProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PayloadEntryCount: 'PayloadEntryCountData' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxAliveScore: -1.0, MinScore: -1.0, PayloadWeight: 1, MaxAlive: -1, MaxCount: 1, MaxScore: -1.0, MinCount: 1 } in Morrison.<br/>
		/// </remarks>
		IPayloadEntryCountData PayloadEntryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureLevelOverrideMin: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int CreatureLevelOverrideMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureLevelOverrideMax: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int CreatureLevelOverrideMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
