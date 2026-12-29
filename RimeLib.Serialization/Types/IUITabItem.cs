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
	/// UITabItem, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IUITabItem :
		IDataContainer
	{
		/// <remarks>
		/// Button: 'UIButtonData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUIButtonData? Button
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubTabs: 'UISubTabItem[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IUISubTabItem?> SubTabs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
