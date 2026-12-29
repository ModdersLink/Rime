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
	/// PrefetchedProbesConfigurationData, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
	/// </remarks>
	public interface IPrefetchedProbesConfigurationData :
		IEntityData
	{
		/// <remarks>
		/// MaxProbeCount: 'QualityScalableInt' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IQualityScalableInt MaxProbeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsScoped: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool IsScoped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
