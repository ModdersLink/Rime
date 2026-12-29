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
	/// UIToggleData, declared in Excalibur, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Talladega.<br/>
	/// Default of UIElementData.ComponentType: 6 in Excalibur.<br/>
	/// </remarks>
	public interface IUIToggleData :
		IUIElementData
	{
		/// <remarks>
		/// ElementData: 'UIElementData[]' in Excalibur, Talladega.<br/>
		/// Flags: none in Excalibur, Talladega.<br/>
		/// </remarks>
		IList<IUIElementData?> ElementData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedIndex: 'Int32' in Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Talladega.<br/>
		/// Default: 0 in Excalibur, Talladega.<br/>
		/// </remarks>
		int SelectedIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
