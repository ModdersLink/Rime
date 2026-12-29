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
	/// UISwitchValueData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IUISwitchValueData :
		IEntityData
	{
		/// <remarks>
		/// DataSource: 'UIDataSourceInfo' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IUIDataSourceInfo DataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventNames: 'CString[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<string> EventNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
