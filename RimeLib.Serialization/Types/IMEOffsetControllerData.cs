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
	/// MEOffsetControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEOffsetControllerData :
		IOffsetControllerData
	{
		/// <remarks>
		/// Interpolator: 'ValueInterpolatorData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IValueInterpolatorData? Interpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxesMultiplicator: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Contact.<br/>
		/// </remarks>
		IVec3 AxesMultiplicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressedOffset: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 CompressedOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestStartOffset: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float TestStartOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 15.0 in Contact.<br/>
		/// </remarks>
		float TestDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
