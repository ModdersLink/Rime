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
	/// PamAIStateTurretFriendlyAttackData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamAIStateTurretFriendlyAttackData :
		IPamAIStateBaseData
	{
		/// <remarks>
		/// MaximumRange: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 80.0 in Pamplona.<br/>
		/// </remarks>
		float MaximumRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MuzzleExitTransform: 'LinearTransform' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		ILinearTransform MuzzleExitTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponRootTransform: 'LinearTransform' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		ILinearTransform WeaponRootTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
