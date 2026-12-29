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
	/// SpatialTarget, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISpatialTarget :
		IGadgetTargetType
	{
		/// <remarks>
		/// AimBehavior: 'GadgetAimBehavior' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AimPositionQuery: null, VerticalInaccuracyMinMax: { Max: 0.0, Min: 0.0 }, HorizontalInaccuracyMinMax: { Max: 0.0, Min: 0.0 }, TestTrajectory: true, _field_0x87930211: false, _field_0x08474f2d: false } in Glacier.<br/>
		/// </remarks>
		IGadgetAimBehavior AimBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x78deb6ab: 'BoolProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBoolProvider? _field_0x78deb6ab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceRange: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 10.0, Min: 0.0 } in Glacier, { Min: 0.0, Max: 10.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange DistanceRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamRelation: 'TeamRelation' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		TeamRelation TeamRelation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 120.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimitRangeToViewDistance: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool LimitRangeToViewDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresLineOfSight: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool RequiresLineOfSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
