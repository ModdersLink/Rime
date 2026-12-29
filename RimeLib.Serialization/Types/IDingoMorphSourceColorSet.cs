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
	/// DingoMorphSourceColorSet, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoMorphSourceColorSet
	{
		/// <summary>
		/// The type of DingoMorphSourceColorSet.Colors, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x3f17b8ce&gt;: '_type_0x3f17b8ce[]' from Dingo.<br/>
		/// IList&lt;I_type_0x1acfb1ec&gt;: '_type_0x1acfb1ec[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ColorsUnion(IList<I_type_0x3f17b8ce>, IList<I_type_0x1acfb1ec>);

		/// <remarks>
		/// SourceColorSetName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string SourceColorSetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Colors: '_type_0x3f17b8ce[]' in Dingo, '_type_0x1acfb1ec[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ColorsUnion Colors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
