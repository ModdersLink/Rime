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
	/// EffectSpawnLodAsset, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IEffectSpawnLodAsset :
		IAsset
	{
		/// <remarks>
		/// MaxTotalActiveInstanceCount: 'QualityScalableInt' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { Low: 400, Medium: 400, High: 400, Ultra: 400, Cinematic: 400 } in Casablanca, { Low: 400, Medium: 400, High: 400, Ultra: 400 } in Tunguska.<br/>
		/// </remarks>
		IQualityScalableInt MaxTotalActiveInstanceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
