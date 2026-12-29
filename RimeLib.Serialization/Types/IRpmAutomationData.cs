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
	/// RpmAutomationData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IRpmAutomationData :
		IDataContainer
	{
		/// <remarks>
		/// RpmAttenuationRange: 'AttenuationRange' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { MaximumAttenuation: 0.0, MinimumAttenuation: 0.0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAttenuationRange RpmAttenuationRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RpmSensitivity: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 1.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float RpmSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RpmCurve: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> RpmCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerGearCurveWeightings: 'CurveWeightings' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { PerGearCurveWeightings: null } in Genesis, Jupiter.<br/>
		/// </remarks>
		ICurveWeightings PerGearCurveWeightings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowGearRpmCurve: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> LowGearRpmCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighGearRpmCurve: 'Vec3[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IVec3> HighGearRpmCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLowAndHighGearCurves: 'Boolean' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: false in Genesis, Jupiter.<br/>
		/// </remarks>
		bool UseLowAndHighGearCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
