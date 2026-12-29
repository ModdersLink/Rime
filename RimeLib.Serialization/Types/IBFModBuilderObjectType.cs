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
	/// BFModBuilderObjectType, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFModBuilderObjectType :
		IModBuilderObjectType
	{
		/// <summary>
		/// The type of BFModBuilderObjectType.OnDataStoreCreatedDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x0d4100d9: '_type_0x0d4100d9' from Glacier.<br/>
		/// _type_0x20a96c71: '_type_0x20a96c71' from Kingston.<br/>
		/// </remarks>
		public union OnDataStoreCreatedDelegateUnion(_type_0x0d4100d9, _type_0x20a96c71);

		/// <remarks>
		/// OnDataStoreCreatedDelegate: '_type_0x0d4100d9' in Glacier, '_type_0x20a96c71' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OnDataStoreCreatedDelegateUnion OnDataStoreCreatedDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataStoreSchematicsType: 'SchematicsBaseAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ISchematicsBaseAsset? DataStoreSchematicsType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
