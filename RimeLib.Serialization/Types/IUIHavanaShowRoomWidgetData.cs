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
	/// UIHavanaShowRoomWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIHavanaShowRoomWidgetData :
		IBFUIWidgetEntityData
	{
		/// <remarks>
		/// ObjectVariationTextures: 'ShowRoomTextures[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IShowRoomTextures> ObjectVariationTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
