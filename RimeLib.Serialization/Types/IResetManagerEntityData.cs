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
	/// ResetManagerEntityData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IResetManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// DefaultRespawnSpeed: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 30.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float DefaultRespawnSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeleportWaitLocation: 'LinearTransform' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter.<br/>
		/// </remarks>
		ILinearTransform TeleportWaitLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventRespawnSpeedScale: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.8 in Genesis, Jupiter.<br/>
		/// </remarks>
		float EventRespawnSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredDistanceToObstacle: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 10.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float RequiredDistanceToObstacle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckTimeOut: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 3.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float StuckTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
