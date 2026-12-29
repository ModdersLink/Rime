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
	/// AIAimSweepData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAIAimSweepData :
		IAIDefaultData,
		IAsset
	{
		/// <remarks>
		/// AimPointsPerSequenceRange: 'AIIntRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 6, Min: 3 } in Glacier, { Min: 3, Max: 6 } in Kingston.<br/>
		/// </remarks>
		IAIIntRange AimPointsPerSequenceRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookDurationPerPointRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 3.0, Min: 1.0 } in Glacier, { Min: 1.0, Max: 3.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange LookDurationPerPointRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingPitchAngleRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 10.0, Min: 0.0 } in Glacier, { Min: 0.0, Max: 10.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange MovingPitchAngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingYawAngleRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 20.0, Min: 5.0 } in Glacier, { Min: 5.0, Max: 20.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange MovingYawAngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StationaryPitchAngleRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 20.0, Min: 0.0 } in Glacier, { Min: 0.0, Max: 20.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange StationaryPitchAngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownAfterSequencesRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 5.0, Min: 1.0 } in Glacier, { Min: 1.0, Max: 5.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange CooldownAfterSequencesRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StationaryYawAngleRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 90.0, Min: 10.0 } in Glacier, { Min: 10.0, Max: 90.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange StationaryYawAngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingEnabledAimSweep: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool MovingEnabledAimSweep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StationaryEnabledAimSweep: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool StationaryEnabledAimSweep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
