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
	/// BFUISquadListEntry, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUISquadListEntry
	{
		/// <remarks>
		/// TeamSquadIdentifier: 'BFUITeamSquadIdentifier' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TeamId: 0, SquadId: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUITeamSquadIdentifier TeamSquadIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLocalSquad: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsLocalSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
