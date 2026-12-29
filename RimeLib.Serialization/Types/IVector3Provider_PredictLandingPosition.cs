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
	/// Vector3Provider_PredictLandingPosition, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IVector3Provider_PredictLandingPosition :
		IVector3Provider
	{
		/// <remarks>
		/// Gravity: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? Gravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartVelocity: 'Vector3Provider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVector3Provider? StartVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartPosition: 'Vector3Provider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVector3Provider? StartPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryPreset: 'PhysicsQueryPreset' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1753840322 in Morrison.<br/>
		/// </remarks>
		PhysicsQueryPreset QueryPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SphereRadius: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float SphereRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeStep: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float TimeStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 3.0 in Morrison.<br/>
		/// </remarks>
		float MaxTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnEndOfParaboleIfNoGround: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ReturnEndOfParaboleIfNoGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
