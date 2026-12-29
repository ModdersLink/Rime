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
	/// DingoIntSettingAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoIntSettingAsset :
		IDingoSettingTypeAsset
	{
		/// <summary>
		/// The type of DingoIntSettingAsset.Values, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xc4c58de6&gt;: '_type_0xc4c58de6[]' from Dingo.<br/>
		/// IList&lt;I_type_0xd93d5782&gt;: '_type_0xd93d5782[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ValuesUnion(IList<I_type_0xc4c58de6>, IList<I_type_0xd93d5782>);

		/// <summary>
		/// The type of DingoIntSettingAsset.DisplayType, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x82c1a852: '_type_0x82c1a852' from Dingo.<br/>
		/// _type_0xb94fbc21: '_type_0xb94fbc21' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union DisplayTypeUnion(_type_0x82c1a852, _type_0xb94fbc21);

		/// <remarks>
		/// Values: '_type_0xc4c58de6[]' in Dingo, '_type_0xd93d5782[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ValuesUnion Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbabecb26: '_type_0x25a4ef0b' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		_type_0x25a4ef0b _field_0xbabecb26
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayType: '_type_0x82c1a852' in Dingo, '_type_0xb94fbc21' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DisplayTypeUnion DisplayType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xde9b1196: '_type_0x5971bda9' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		_type_0x5971bda9 _field_0xde9b1196
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
