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
	/// DingoServerVoipSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoServerVoipSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Matchmake: 'DingoServerVoipMatchmakeSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ExcludedLevels: "levels/game/DingoLevel_Root/DingoLevel_Root|levels/game/DingoLevel_FTUE_Island/DingoLevel_FTUE_Island", AllowedLevels: "*", Interval: 1.0, MaxSessionMembers: 32, BudgetEvictionRelaxHoldSeconds: 10.0, Mode: 0, BudgetProbeBackstopSeconds: 45.0, Enabled: true, PriorityGroupsEnabled: true, SmearStepAcrossInterval: true, BudgetEvictionEnabled: true } in Dingo, { AllowedLevels: "", MaxSessionMembers: 32, Mode: 0, Interval: 1.0, BudgetProbeBackstopSeconds: 45.0, BudgetEvictionRelaxHoldSeconds: 10.0, BudgetEvictionEnabled: true, SmearStepAcrossInterval: true, PriorityGroupsEnabled: true, Enabled: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoServerVoipMatchmakeSettings Matchmake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxGameTemplateDedicated: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "gameGroupDedicatedServer" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string ProxGameTemplateDedicated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxGameTemplateTool: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "gameGroupPeerHostedServer" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string ProxGameTemplateTool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamePool: 'DingoServerVoipGamePoolSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { OverfillGrace: 10.0, Size: 20, MergeMargin: 8, MergeHoldSeconds: 5.0 } in Dingo, { OverfillGrace: 10.0, MergeMargin: 8, Size: 20, MergeHoldSeconds: 5.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoServerVoipGamePoolSettings GamePool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Voronoi: 'DingoServerVoipVoronoiSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { MembersPerSeedFraction: 0.75, SeedStickiness: 4.0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoServerVoipVoronoiSettings Voronoi
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Nearest: 'DingoServerVoipNearestSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { EvictHysteresis: 6.0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoServerVoipNearestSettings Nearest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
