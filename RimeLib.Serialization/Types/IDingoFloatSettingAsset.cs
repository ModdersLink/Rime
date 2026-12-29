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
	/// DingoFloatSettingAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoFloatSettingAsset :
		IDingoSettingTypeAsset
	{
		/// <summary>
		/// The type of DingoFloatSettingAsset.Values, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xeb7ddf0a&gt;: '_type_0xeb7ddf0a[]' from Dingo.<br/>
		/// IList&lt;I_type_0x944df72b&gt;: '_type_0x944df72b[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ValuesUnion(IList<I_type_0xeb7ddf0a>, IList<I_type_0x944df72b>);

		/// <remarks>
		/// Values: '_type_0xeb7ddf0a[]' in Dingo, '_type_0x944df72b[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ValuesUnion Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbabecb26: '_type_0x213f148d' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		_type_0x213f148d _field_0xbabecb26
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xde9b1196: '_type_0x2bd86e84' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		_type_0x2bd86e84 _field_0xde9b1196
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
