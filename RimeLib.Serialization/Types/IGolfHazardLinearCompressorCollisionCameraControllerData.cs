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
	/// GolfHazardLinearCompressorCollisionCameraControllerData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfHazardLinearCompressorCollisionCameraControllerData :
		ILinearCompressorCollisionCameraControllerData
	{
		/// <remarks>
		/// HoleId: 'DynamicCameraInteger' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Variable: null, Value: -1 } in Talladega.<br/>
		/// </remarks>
		IDynamicCameraInteger HoleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HazardFunctions: 'IGolfHazardFunction[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IIGolfHazardFunction?> HazardFunctions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetCompressionTargetAccelerationThreshold: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 800.0 in Talladega.<br/>
		/// </remarks>
		float ResetCompressionTargetAccelerationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetChangeDifferenceDegrees: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 30.0 in Talladega.<br/>
		/// </remarks>
		float TargetChangeDifferenceDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HazardCheckDistance: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 3.0 in Talladega.<br/>
		/// </remarks>
		float HazardCheckDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
