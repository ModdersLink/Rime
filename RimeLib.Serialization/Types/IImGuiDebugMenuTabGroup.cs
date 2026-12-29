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
	/// ImGuiDebugMenuTabGroup, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IImGuiDebugMenuTabGroup :
		IImGuiDebugMenuItem
	{
		/// <remarks>
		/// Tabs: 'ImGuiDebugMenuTab[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IImGuiDebugMenuTab> Tabs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
