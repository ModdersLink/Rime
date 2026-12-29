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
	/// PamAICoordinatorData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamAICoordinatorData :
		IAICoordinatorData
	{
		/// <remarks>
		/// AimingPenalties: 'AimingPenalty[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IAimingPenalty> AimingPenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimePenaltyMultiplier: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1.0 in Pamplona.<br/>
		/// </remarks>
		float TimePenaltyMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrepareAttackSettings: 'TicketSettingList' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { Settings: null } in Pamplona.<br/>
		/// </remarks>
		ITicketSettingList PrepareAttackSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttackSettings: 'TicketSettingList' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { Settings: null } in Pamplona.<br/>
		/// </remarks>
		ITicketSettingList MeleeAttackSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
