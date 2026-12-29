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
	/// AISoldierSpawnTemplateData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAISoldierSpawnTemplateData :
		ICharacterSpawnTemplateData
	{
		/// <remarks>
		/// Tactics: 'SoldierTactics' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ISoldierTactics? Tactics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectiles: 'BattleAIProjectile[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBattleAIProjectile?> Projectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeProjectile: 'BattleAIProjectile' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBattleAIProjectile? MeleeProjectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverZonesOverride: 'CoverZones' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ICoverZones? CoverZonesOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NpcUniqueId: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1135872754 in Casablanca, -1 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int NpcUniqueId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlertTransitions: 'AlertTransitionsAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAlertTransitionsAsset? AlertTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlertPropagationSpeed: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float AlertPropagationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetLostTime: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float TargetLostTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsLocoSettings: 'PhysicsLocoSettings' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IPhysicsLocoSettings? PhysicsLocoSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterCustomizationAsset: 'CharacterCustomizationAsset' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ICharacterCustomizationAsset? CharacterCustomizationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaggersAllowed: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool StaggersAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyPlayerCollisionEnabled: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool FriendlyPlayerCollisionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAIAlertEnemyTeam: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AllowAIAlertEnemyTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedToBeMeleeChargeTarget: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AllowedToBeMeleeChargeTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanBeRevived: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool CanBeRevived
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectile: 'AntEnumeration' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAntEnumeration? Projectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Melee: 'AntEnumeration' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAntEnumeration? Melee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierMeleeType: 'SoldierMeleeType' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		SoldierMeleeType SoldierMeleeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireHeightOffset: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float FireHeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtrapolateAfterLOSLostTime: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float ExtrapolateAfterLOSLostTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowHoverFromCover: 'Boolean' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AllowHoverFromCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
