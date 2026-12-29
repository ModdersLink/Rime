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
	/// AISmokeGrenadeGadget, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAISmokeGrenadeGadget :
		IGadgetBase
	{
		/// <remarks>
		/// MinThrowDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float MinThrowDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxThrowDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 30.0 in Casablanca.<br/>
		/// </remarks>
		float MaxThrowDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectile: 'BattleAIProjectile' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBattleAIProjectile? Projectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObscureReviveBehavior: 'AISmokeGrenadeObscureReviveBehavior' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { PercentOfDistanceBetweenCorpseAndEnemyToThrow: 0.0, MinDistanceBetweenCorpseAndEnemyToThrow: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IAISmokeGrenadeObscureReviveBehavior ObscureReviveBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveTargetBehavior: 'AISmokeGrenadePassiveTargetBehavior' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { PercentOfDistanceBetweenAIAndTargetToThrow: 0.5, MinDistanceFromAIToThrow: 0.0, EnableSmokeGrenadesAgainstPassiveTarget: true } in Casablanca.<br/>
		/// </remarks>
		IAISmokeGrenadePassiveTargetBehavior PassiveTargetBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProtectFriendliesBehavior: 'AISmokeGrenadeToProtectFriendliesBehavior' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { PercentOfDistanceBetweenVictimAndEnemyToThrow: 0.5, MinDistanceFromVictimToThrow: 0.0, EnableSmokeGrenadesToProtectFriendlies: true } in Casablanca.<br/>
		/// </remarks>
		IAISmokeGrenadeToProtectFriendliesBehavior ProtectFriendliesBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObscureFriendlyRevives: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool ObscureFriendlyRevives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
