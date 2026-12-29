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
	/// CulledRegionsCollection, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ICulledRegionsCollection
	{
		/// <summary>
		/// The type of CulledRegionsCollection.CulledRegions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x8c3d66d3&gt;: '_type_0x8c3d66d3[]' from Dingo.<br/>
		/// IList&lt;I_type_0x74994ff9&gt;: '_type_0x74994ff9[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union CulledRegionsUnion(IList<I_type_0x8c3d66d3>, IList<I_type_0x74994ff9>);

		/// <remarks>
		/// CulledRegions: '_type_0x8c3d66d3[]' in Dingo, '_type_0x74994ff9[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		CulledRegionsUnion CulledRegions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
