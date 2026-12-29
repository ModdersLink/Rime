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
	/// PersonalizationLoadoutPaintJob, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationLoadoutPaintJob
	{
		/// <remarks>
		/// PatternRegions: 'PersonalizationLoadoutPaintJobRegion[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationLoadoutPaintJobRegion> PatternRegions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaintJob: 'PersonalizationPaintJob' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPersonalizationPaintJob? PaintJob
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaintJobId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid PaintJobId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
