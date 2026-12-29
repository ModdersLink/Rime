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
	/// DamageSectionSettings, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IDamageSectionSettings :
		IStarshipBaseConfig
	{
		/// <remarks>
		/// PartDamageMultiplier: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? PartDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageApplied: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DamageApplied
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HullDamageMultiplier: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? HullDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyedHullDamageMultiplier: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DestroyedHullDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyedDamageSectionMaterialOverride: 'MaterialDecl' in Incom.<br/>
		/// Flags: Blittable in Incom.<br/>
		/// Default: { Packed: 0 } in Incom.<br/>
		/// </remarks>
		IMaterialDecl DestroyedDamageSectionMaterialOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecentlyDestroyedDamageSectionDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 3.0 in Incom.<br/>
		/// </remarks>
		float RecentlyDestroyedDamageSectionDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilenceDestroyedDamageSectionEvents: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool SilenceDestroyedDamageSectionEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
