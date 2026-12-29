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
	/// AnimatedElementWidgetData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IAnimatedElementWidgetData :
		IRimeWidgetEntityData
	{
		/// <remarks>
		/// Animations: 'ElementAnimation[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IElementAnimation> Animations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunUpdatesAutomatically: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool RunUpdatesAutomatically
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
