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
	/// AudioTagLegacyComponentGroupData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IAudioTagLegacyComponentGroupData :
		IGameObjectData
	{
		/// <summary>
		/// The type of AudioTagLegacyComponentGroupData.MemberData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xdbc4adc5?&gt;: '_type_0xdbc4adc5[]' from Dingo.<br/>
		/// IList&lt;I_type_0x61af678a?&gt;: '_type_0x61af678a[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union MemberDataUnion(IList<I_type_0xdbc4adc5?>, IList<I_type_0x61af678a?>);

		/// <remarks>
		/// MemberData: '_type_0xdbc4adc5[]' in Dingo, '_type_0x61af678a[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		MemberDataUnion MemberData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
