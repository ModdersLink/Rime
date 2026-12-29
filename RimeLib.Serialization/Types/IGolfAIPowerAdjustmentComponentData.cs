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
	/// GolfAIPowerAdjustmentComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfAIPowerAdjustmentComponentData :
		IGolfAIShotAdjustmentComponentData
	{
		/// <remarks>
		/// PowerOffset: 'FloatCurve' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IFloatCurve? PowerOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerIterations: 'FloatCurve' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IFloatCurve? PowerIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDistanceScaling: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool UseDistanceScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
