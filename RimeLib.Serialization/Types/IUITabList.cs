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
	/// UITabList, declared in Excalibur, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, PVZGW3.<br/>
	/// </remarks>
	public interface IUITabList :
		IDataContainer
	{
		/// <remarks>
		/// Tabs: 'UIButtonData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IUIButtonData?> Tabs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListItems: 'UITab[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IUITab?> ListItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
