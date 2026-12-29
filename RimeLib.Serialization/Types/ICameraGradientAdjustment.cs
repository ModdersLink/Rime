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
	/// CameraGradientAdjustment, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Genesis, Jupiter, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ICameraGradientAdjustment
	{
		/// <remarks>
		/// Downwards: 'CameraGradientParams' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 } in Excalibur, Genesis, Jupiter, { RestPositionScalar: 1.0, LookAtAngleScalar: 1.0 } in Roboto.<br/>
		/// </remarks>
		ICameraGradientParams Downwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Upwards: 'CameraGradientParams' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 } in Excalibur, Genesis, Jupiter, { RestPositionScalar: 1.0, LookAtAngleScalar: 1.0 } in Roboto.<br/>
		/// </remarks>
		ICameraGradientParams Upwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumGradient: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 10.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaximumGradient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
