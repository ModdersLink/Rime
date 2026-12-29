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
	/// ForceFootstepGroundBuffEffectData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IForceFootstepGroundBuffEffectData :
		IBuffEffectData
	{
		/// <remarks>
		/// Material: 'MaterialDecl' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Packed: 0 } in PVZGW3.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLevelEntityBusForEffect: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseLevelEntityBusForEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFallbackFootstepsIfAnimationCulled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseFallbackFootstepsIfAnimationCulled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
