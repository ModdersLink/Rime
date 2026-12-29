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
	/// BFModBuilderDataStorePluginData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFModBuilderDataStorePluginData :
		IModBuilderPluginData
	{
		/// <summary>
		/// The type of BFModBuilderDataStorePluginData.OnServerRegisterGlobalDataStoreDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x65c9719a: '_type_0x65c9719a' from Glacier.<br/>
		/// _type_0xb01d3317: '_type_0xb01d3317' from Kingston.<br/>
		/// </remarks>
		public union OnServerRegisterGlobalDataStoreDelegateUnion(_type_0x65c9719a, _type_0xb01d3317);

		/// <remarks>
		/// OnServerRegisterGlobalDataStoreDelegate: '_type_0x65c9719a' in Glacier, '_type_0xb01d3317' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OnServerRegisterGlobalDataStoreDelegateUnion OnServerRegisterGlobalDataStoreDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalDataStoreSchematicsType: 'SchematicsBaseAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ISchematicsBaseAsset? GlobalDataStoreSchematicsType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
