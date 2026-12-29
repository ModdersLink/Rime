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
	/// BFCoverEntityData, declared in Havana, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Warsaw.<br/>
	/// </remarks>
	public interface IBFCoverEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// Covers: 'BFCoverData[]' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IList<IBFCoverData> Covers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealOnInit: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool HealOnInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
