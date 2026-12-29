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
	/// PrefetchedProbesConfigurationDynamicState, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
	/// </remarks>
	public interface IPrefetchedProbesConfigurationDynamicState
	{
		/// <remarks>
		/// MaxProbeCount: 'QualityScalableInt' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo, Dingo_1.0.32.5, Glacier, { Low: 0, Medium: 0, High: -1, Ultra: -1 } in FC26.<br/>
		/// </remarks>
		IQualityScalableInt MaxProbeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
