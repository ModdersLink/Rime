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
	/// CollisionChimeraActionData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICollisionChimeraActionData :
		ICameraChimeraActionData
	{
		/// <remarks>
		/// TrackableOffset: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 TrackableOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecompressionInterpolator: 'ChimeraInterpolatorData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraInterpolatorData? DecompressionInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionInterpolator: 'ChimeraInterpolatorData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraInterpolatorData? CompressionInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionData: 'ChimeraCollisionData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraCollisionData? CollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
