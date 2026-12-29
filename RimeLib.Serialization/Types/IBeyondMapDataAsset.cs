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
	/// BeyondMapDataAsset, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondMapDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RuntimeFloorOverrides: 'BeyondRuntimeRoomFloorOverrideData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondRuntimeRoomFloorOverrideData? RuntimeFloorOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Decks: 'BeyondMapDeckData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBeyondMapDeckData?> Decks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquivalentRooms: 'BeyondEquivalentRoomsData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondEquivalentRoomsData? EquivalentRooms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
