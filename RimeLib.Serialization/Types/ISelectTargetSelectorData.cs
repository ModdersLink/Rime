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
	/// SelectTargetSelectorData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ISelectTargetSelectorData :
		IBaseTargetingMethodData
	{
		/// <remarks>
		/// RequiredTargetTags: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint RequiredTargetTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigidBodyTargetableTargetConeAngleOverDistance: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? RigidBodyTargetableTargetConeAngleOverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetComputerScoringSettings: 'TargetComputerScoringSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITargetComputerScoringSettings? TargetComputerScoringSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingConeAngle: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 30.0 in Incom.<br/>
		/// </remarks>
		float TargetingConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingRangeMax: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5000.0 in Incom.<br/>
		/// </remarks>
		float TargetingRangeMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingRangeMin: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 25.0 in Incom.<br/>
		/// </remarks>
		float TargetingRangeMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigidBodyTargetableTargetConeDistanceMultiplier: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.2 in Incom.<br/>
		/// </remarks>
		float RigidBodyTargetableTargetConeDistanceMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
