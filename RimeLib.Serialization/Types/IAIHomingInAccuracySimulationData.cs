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
	/// AIHomingInAccuracySimulationData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAIHomingInAccuracySimulationData :
		IAIAccuracySimulationData
	{
		/// <remarks>
		/// maxAccuracy: 'FloatCurve' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatCurve? maxAccuracy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// maxAccuracyOverride: 'FloatProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatProvider? maxAccuracyOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarLimit: 'AccuracyLimitSettings' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { _field_0x45c58c17: 0.0, _field_0xc60a9df4: 0.5, Distance: 100.0, MinRadius: 0.5, MaxRadiusVertical: 5.0, _field_0x09260960: 0.5, _field_0xfabbef53: 0.0, MaxRadius: 5.0, MinRadiusVertical: 0.5, UseEllipse: false } in Glacier, { MaxRadius: 5.0, Distance: 100.0, MinRadius: 0.5 } in Kingston.<br/>
		/// </remarks>
		IAccuracyLimitSettings FarLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearLimit: 'AccuracyLimitSettings' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { _field_0x45c58c17: 0.0, _field_0xc60a9df4: 0.5, Distance: 5.0, MinRadius: 0.25, MaxRadiusVertical: 2.0, _field_0x09260960: 0.5, _field_0xfabbef53: 0.0, MaxRadius: 2.0, MinRadiusVertical: 0.25, UseEllipse: false } in Glacier, { MaxRadius: 2.0, Distance: 5.0, MinRadius: 0.25 } in Kingston.<br/>
		/// </remarks>
		IAccuracyLimitSettings NearLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAimOffsetFarLimit: 'VerticalAimOffsetSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { VerticalAimOffset: 0.0, Distance: 100.0 } in Glacier.<br/>
		/// </remarks>
		IVerticalAimOffsetSettings VerticalAimOffsetFarLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAimOffsetNearLimit: 'VerticalAimOffsetSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { VerticalAimOffset: 0.0, Distance: 5.0 } in Glacier.<br/>
		/// </remarks>
		IVerticalAimOffsetSettings VerticalAimOffsetNearLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimPosUpdateRate: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AimPosUpdateRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
