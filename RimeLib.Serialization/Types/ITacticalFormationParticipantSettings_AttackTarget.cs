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
	/// TacticalFormationParticipantSettings_AttackTarget, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITacticalFormationParticipantSettings_AttackTarget :
		ITacticalFormationParticipantSettings
	{
		/// <remarks>
		/// AttackCircleSettings: 'TacticalFormationParticipantSettings_AttackTargetCircle[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITacticalFormationParticipantSettings_AttackTargetCircle> AttackCircleSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
