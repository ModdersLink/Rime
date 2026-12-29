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
	/// BiomeInstanceDensityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IBiomeInstanceDensityData
	{
		/// <remarks>
		/// Instances: 'InstanceDensityData' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { InstancesForMinDensity: 0, InstancesForMaxDensity: 32, DensityAreaMultiplier: 1.0, OutsideMainAreaInfluence: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IInstanceDensityData Instances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombinationType: 'BiomeCombinationType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2 in Casablanca.<br/>
		/// </remarks>
		BiomeCombinationType CombinationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
