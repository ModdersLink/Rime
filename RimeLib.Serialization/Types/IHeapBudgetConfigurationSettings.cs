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
	/// HeapBudgetConfigurationSettings, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "HeapBudgetConfiguration" in Contact.<br/>
	/// </remarks>
	public interface IHeapBudgetConfigurationSettings :
		ISystemSettings
	{
		/// <remarks>
		/// HeapBudgetInfos: 'HeapBudgetInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeapBudgetInfo> HeapBudgetInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeapBudgetInfosXboxOne: 'HeapBudgetInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeapBudgetInfo> HeapBudgetInfosXboxOne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeapBudgetInfosPS4: 'HeapBudgetInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeapBudgetInfo> HeapBudgetInfosPS4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreHeapsContaining: 'CString[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<string> IgnoreHeapsContaining
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
