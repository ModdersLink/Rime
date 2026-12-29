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
	/// NearbyInstanceCountTag, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface INearbyInstanceCountTag :
		IDataContainer
	{
		/// <remarks>
		/// MaxNearbyInstanceCount: 'QualityScalableInt' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0 } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IQualityScalableInt MaxNearbyInstanceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearbyRadius: 'QualityScalableFloat' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IQualityScalableFloat NearbyRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
