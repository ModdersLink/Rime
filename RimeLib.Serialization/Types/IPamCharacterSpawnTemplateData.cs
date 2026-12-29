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
	/// PamCharacterSpawnTemplateData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamCharacterSpawnTemplateData :
		ICharacterSpawnTemplateData
	{
		/// <remarks>
		/// AISpecialization: 'AISpecialization' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IAISpecialization? AISpecialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthOverride: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: -1.0 in Pamplona.<br/>
		/// </remarks>
		float HealthOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverIndexStart: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int VoiceOverIndexStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverIndexStop: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int VoiceOverIndexStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatDropChanceOverride: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: -1.0 in Pamplona.<br/>
		/// </remarks>
		float CombatDropChanceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeParameters: 'PamMeleeParameters' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { OpportunityAttackRange: 6.0, MaxHeightDifference: 1.5, AttackIdleCooldownTime: 0.5, ShiftDistrctionCooldownTime: 1.5 } in Pamplona.<br/>
		/// </remarks>
		IPamMeleeParameters MeleeParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponBlueprint: 'PamCharacterWeaponBlueprint' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamCharacterWeaponBlueprint? WeaponBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNetworkedResource: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool IsNetworkedResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
