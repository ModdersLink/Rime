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
	/// PamAIFireManagerBaseData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamAIFireManagerBaseData :
		IAIFireManagerData
	{
		/// <remarks>
		/// WeaponTransform: 'LinearTransform' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		ILinearTransform WeaponTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAtBone: 'GameplayBones' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 3 in Pamplona.<br/>
		/// </remarks>
		GameplayBones AimAtBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
