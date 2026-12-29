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
	/// SquadronAISquadronEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISquadronAISquadronEntityData :
		IEntityData
	{
		/// <remarks>
		/// TargetingRules: 'SquadronTargetingRules' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { EngagementMode: 0, DefaultMaxAttackersPerTarget: 3, MaxSearchRadius: 2500.0, MinNewTargetDistance: 250.0, MinTimeBeforeTargetSwitch: 1.0, RequiredTargetTags: 0, SquadronAttackerScoreWeight: 1.0, MakeSquadronAttackersPriority: true, PreferSquadronLeaderTargets: true, OnlyConsiderAheadTargets: false } in Walrus.<br/>
		/// </remarks>
		ISquadronTargetingRules TargetingRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadershipType: 'SquadronLeadershipType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1 in Walrus.<br/>
		/// </remarks>
		SquadronLeadershipType LeadershipType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTargetTagsOverride: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint RequiredTargetTagsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEnabled: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool StartEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldAssignSquadGroupId: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool ShouldAssignSquadGroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
