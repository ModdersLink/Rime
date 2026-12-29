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
	/// SpreadsheetColumn, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ISpreadsheetColumn :
		IDataContainer
	{
		/// <remarks>
		/// ColumnInfo: 'SpreadsheetColumnDefinitionData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Key: "", Hint: "", HeaderText: "", Sid: "", HorizontalAlignment: 0, Width: 100.0, SortOrder: 0, CellType: 3, IsFocusable: true, IsGamertag: false, Hidden: false } in Talladega.<br/>
		/// </remarks>
		ISpreadsheetColumnDefinitionData ColumnInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataProviderId: 'Guid' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Talladega.<br/>
		/// </remarks>
		Guid DataProviderId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortOrder: 'SpreadsheetSortOrder' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		SpreadsheetSortOrder SortOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
