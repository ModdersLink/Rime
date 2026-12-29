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
	/// SimpleVolumetricsDynamicState, declared in Excalibur, Incom, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Blittable | Homogeneous | ValueType in Incom, Roboto, Walrus.<br/>
	/// </remarks>
	public interface ISimpleVolumetricsDynamicState
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Excalibur, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Emission: 'Vec3' in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Default: { x: 1.0, y: 0.971, z: 0.914 } in Excalibur, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		IVec3 Emission
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmissionScale: 'Float32' in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Default: 1.0 in Excalibur, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		float EmissionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Exponent: 'Float32' in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Default: 1.0 in Excalibur, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		float Exponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Default: 0 in Excalibur, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: true in Excalibur, Roboto.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
