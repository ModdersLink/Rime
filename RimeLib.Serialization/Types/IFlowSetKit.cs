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
	/// FlowSetKit, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFlowSetKit :
		IMessageCenter_MessageBase
	{
		/// <remarks>
		/// Kit: 'TeamKit' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { TeamDbId: 0, CustomKitPrimaryColour: 0, CustomCrestAssetId: 0, TeamId: 0, TeamKitType: 0, TeamKitCompetitionId: -1, TeamKitBadgeLeftSleeveId: -1, TeamKitArmbandType: -1, TeamKitArmbandId: -1, CustomKitFontColour: 0, TeamKitBadgeRightSleeveId: -1, CustomKitTertiaryColour: 0, CustomKitSecondaryColour: 0, TeamKitYear: 0, TeamKitBadgeChestId: -1, ForceUseCustomCrest: false, IsCustomTeam: false, TeamKitUseIndoorBoots: false } in FC25, FC26.<br/>
		/// </remarks>
		ITeamKit Kit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Side: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Side
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
