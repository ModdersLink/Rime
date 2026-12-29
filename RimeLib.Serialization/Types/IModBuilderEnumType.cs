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
	/// ModBuilderEnumType, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderEnumType :
		IModBuilderTypeBase,
		IModBuilderEnumValue
	{
		/// <summary>
		/// The type of ModBuilderEnumType.EnumValueLists, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IModBuilderEnumValueListInfo&gt;: 'ModBuilderEnumValueListInfo[]' from Glacier.<br/>
		/// IList&lt;IModBuilderEnumList&gt;: 'ModBuilderEnumList[]' from Kingston.<br/>
		/// </remarks>
		public union EnumValueListsUnion(IList<IModBuilderEnumValueListInfo>, IList<IModBuilderEnumList>);

		/// <remarks>
		/// ValueName: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string ValueName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumValueLists: 'ModBuilderEnumValueListInfo[]' in Glacier, 'ModBuilderEnumList[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		EnumValueListsUnion EnumValueLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
