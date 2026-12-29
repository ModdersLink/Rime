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
	/// WorldAmbienceSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IWorldAmbienceSettings :
		ISystemSettings
	{
		/// <remarks>
		/// MaxEmitterCount: 'QualityScalableUint' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Low: 5, Medium: 5, High: 5, Ultra: 5 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IQualityScalableUint MaxEmitterCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBehaviorCountPerFrame: 'QualityScalableUint' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Low: 20, Medium: 20, High: 20, Ultra: 20 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IQualityScalableUint MaxBehaviorCountPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbienceQualityLevel: 'QualityLevel' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		QualityLevel AmbienceQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
