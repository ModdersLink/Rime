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
	/// UIHeadMorphSliderStyle, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIHeadMorphSliderStyle :
		IUIHeadMorphSliderBase
	{
		/// <remarks>
		/// RuntimeStyleChooser: 'RuntimeStyleChooser[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IRuntimeStyleChooser> RuntimeStyleChooser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledSliders: 'SliderStyleDisabledSlider[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ISliderStyleDisabledSlider?> DisabledSliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
