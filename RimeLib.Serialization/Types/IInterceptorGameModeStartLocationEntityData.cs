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
	/// InterceptorGameModeStartLocationEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IInterceptorGameModeStartLocationEntityData :
		IEntityData
	{
		/// <remarks>
		/// CopStartSpeed: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float CopStartSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopLocation: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform CopLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RacerLocation: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform RacerLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RacerStartSpeed: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float RacerStartSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
