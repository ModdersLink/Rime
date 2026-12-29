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
	/// SquadronAIDriverEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISquadronAIDriverEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputMap: 'SquadronAIInputMap' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { PitchAction: -754024050, YawAction: -1921408025, RollAction: 1018573301, ThrottleAction: -442021152 } in Walrus.<br/>
		/// </remarks>
		ISquadronAIInputMap InputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryIndex: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		int EntryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageGiverNameStringId: 'LocalizedStringId' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedStringId? DamageGiverNameStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGhost: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool IsGhost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
