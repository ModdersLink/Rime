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
	/// BeyondDamageInfoBase, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondDamageInfoBase :
		IGameDataContainer
	{
		/// <remarks>
		/// IsAltFireDamage: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? IsAltFireDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnAppliedDamage: 'OnAppliedDamageData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IOnAppliedDamageData? OnAppliedDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactMaterial: 'MaterialDecl' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Packed: 0 } in Beyond.<br/>
		/// </remarks>
		IMaterialDecl ImpactMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactEffectOrientation: 'BWProjectileEffectOrientation' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		BWProjectileEffectOrientation ImpactEffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PenetrationMaterial: 'MaterialDecl' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Packed: 0 } in Beyond.<br/>
		/// </remarks>
		IMaterialDecl PenetrationMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMaterial: 'MaterialDecl' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Packed: 0 } in Beyond.<br/>
		/// </remarks>
		IMaterialDecl DamageMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFriendlyFire: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AllowFriendlyFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
