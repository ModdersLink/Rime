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
	/// WheelDetectorComponentData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IWheelDetectorComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BoundsMax: 'Vec3' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 2.0 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 BoundsMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundsMin: 'Vec3' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: -1.0, y: -1.0, z: -2.0 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 BoundsMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 7.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerRadius: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 7.0 in Jupiter.<br/>
		/// </remarks>
		float TriggerRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportToProjectile: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool ReportToProjectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
