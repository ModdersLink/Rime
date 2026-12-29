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
	/// DingoMixerGroupData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoMixerGroupData
	{
		/// <summary>
		/// The type of DingoMixerGroupData.Properties, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x07b22728?&gt;: '_type_0x07b22728[]' from Dingo.<br/>
		/// IList&lt;I_type_0x9553eae8?&gt;: '_type_0x9553eae8[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union PropertiesUnion(IList<I_type_0x07b22728?>, IList<I_type_0x9553eae8?>);

		/// <remarks>
		/// Group: 'MixGroup' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IMixGroup? Group
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Properties: '_type_0x07b22728[]' in Dingo, '_type_0x9553eae8[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		PropertiesUnion Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
