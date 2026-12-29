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
	/// BFCollectibleItem, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFCollectibleItem :
		IDataContainer
	{
		/// <remarks>
		/// LevelName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string LevelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectibleBlueprint: 'SpatialPrefabBlueprint' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISpatialPrefabBlueprint? CollectibleBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectibleId: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int CollectibleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestIdHash: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint QuestIdHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
