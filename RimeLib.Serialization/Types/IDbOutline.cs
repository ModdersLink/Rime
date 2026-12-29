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
	/// DbOutline, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IDbOutline
	{
		/// <remarks>
		/// Tables: 'TableOutline[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ITableOutline> Tables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnCreationCommands: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> OnCreationCommands
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
