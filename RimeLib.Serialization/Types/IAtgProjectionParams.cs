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
	/// AtgProjectionParams, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26.<br/>
	/// </remarks>
	public interface IAtgProjectionParams
	{
		/// <remarks>
		/// Transform: 'CraniumProjectionDecalTransform' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Upward: { x: 0.0, y: 0.0, z: 0.0 }, Translation: { x: 0.0, y: 0.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0, DistanceScale: 1.0 } in FC26.<br/>
		/// </remarks>
		ICraniumProjectionDecalTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadingDegrees: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float FadingDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
