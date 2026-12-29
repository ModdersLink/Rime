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
	/// EncounterScenarioRoomTagInclusionFilter, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IEncounterScenarioRoomTagInclusionFilter :
		IEncounterScenarioFilter
	{
		/// <remarks>
		/// InclusionRoomTags: 'RoomTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: null } in Beyond.<br/>
		/// </remarks>
		IRoomTagList InclusionRoomTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeVisibleConnectedRoom: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool IncludeVisibleConnectedRoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
