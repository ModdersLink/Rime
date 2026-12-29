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
	/// BoatSimulationConfig, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBoatSimulationConfig
	{
		/// <remarks>
		/// WaterResistanceAxisMod: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 WaterResistanceAxisMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterFrictionAxisMod: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 WaterFrictionAxisMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterDampeningMod: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float WaterDampeningMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LiftModifier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float LiftModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
