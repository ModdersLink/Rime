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
	/// WeaponBoneAttachedEffectModifier, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IWeaponBoneAttachedEffectModifier :
		IWeaponModifierDynamicBase
	{
		/// <remarks>
		/// BoneAttachedEffect: 'WeaponBoneAttachedEffectData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponBoneAttachedEffectData? BoneAttachedEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneAttachedLensFlare: 'WeaponLensFlareData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponLensFlareData? BoneAttachedLensFlare
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightType: 'WeaponLightModifierType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		WeaponLightModifierType LightType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlMode: 'WeaponLightControlMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		WeaponLightControlMode ControlMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizationTags: 'CategorizationTagCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICategorizationTagCollection? CategorizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizationTagsToOverride: 'CategorizationTagCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICategorizationTagCollection? CategorizationTagsToOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponBoneAttachedEffectModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponBoneAttachedEffectModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
