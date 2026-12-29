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
	/// UIRenderTargetRegionLevelDescriptionComponent, declared in Casablanca, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IUIRenderTargetRegionLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// Atlases: 'UIRenderTargetAtlasRects[]' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IList<IUIRenderTargetAtlasRects> Atlases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
