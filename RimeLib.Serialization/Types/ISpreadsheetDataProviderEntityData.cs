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
	/// SpreadsheetDataProviderEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ISpreadsheetDataProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// UsersName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string UsersName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataTypeIn: 'TypeRef' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// </remarks>
		TypeRef DataTypeIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldHashesInput: 'SpreadsheetFieldHashInfo[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ISpreadsheetFieldHashInfo> FieldHashesInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnsDefinition: 'SpreadsheetColumnDefinitionList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ISpreadsheetColumnDefinitionList? ColumnsDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveUserIndex: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int ActiveUserIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
