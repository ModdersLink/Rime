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
	/// PlayerMESoldierTargetingComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPlayerMESoldierTargetingComponentData :
		IMESoldierTargetingComponentData
	{
		/// <remarks>
		/// TargetFinderSettings: 'TargetingTargetFinderSettingsAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITargetingTargetFinderSettingsAsset? TargetFinderSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingBracketPrefab: 'PrefabBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPrefabBlueprint? TargetingBracketPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToMaxAdhesion: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? TimeToMaxAdhesion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToMaxFriction: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? TimeToMaxFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowTargetUI: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? ShowTargetUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyHealthUIMinScreenY: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 200.0 in Contact.<br/>
		/// </remarks>
		float EnemyHealthUIMinScreenY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyAimingTeamId: 'TeamId' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 8 in Contact.<br/>
		/// </remarks>
		TeamId FriendlyAimingTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
