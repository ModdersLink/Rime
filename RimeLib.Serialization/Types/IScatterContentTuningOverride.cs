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
	/// ScatterContentTuningOverride, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IScatterContentTuningOverride :
		IDataContainer
	{
		/// <remarks>
		/// SpawnOuterRange: 'QualityScalableFloat' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Contact, DAI.<br/>
		/// </remarks>
		IQualityScalableFloat SpawnOuterRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnInnerRange: 'QualityScalableFloat' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Contact, DAI.<br/>
		/// </remarks>
		IQualityScalableFloat SpawnInnerRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeSpawnOuterRange: 'QualityScalableFloat' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Contact, DAI.<br/>
		/// </remarks>
		IQualityScalableFloat DeSpawnOuterRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearRangeScale: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: -1.0 in Contact, DAI.<br/>
		/// </remarks>
		float RearRangeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
