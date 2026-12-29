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
	/// UITableColumn, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12.<br/>
	/// </remarks>
	public interface IUITableColumn
	{
		/// <remarks>
		/// ColumnHeader: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string ColumnHeader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnValues: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo ColumnValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
