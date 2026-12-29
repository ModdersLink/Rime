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
	/// UISpatialWidgetEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// Default of UIScreenRenderEntityData.UseGameViewProjection: true in Contact, Morrison.<br/>
	/// Default of UIScreenRenderEntityData.CenterScreen: true in Contact, Morrison.<br/>
	/// Default of UIScreenRenderEntityData.EnableDepthCulling: true in Morrison.<br/>
	/// </remarks>
	public interface IUISpatialWidgetEntityData :
		IUIScreenRenderEntityData
	{
		/// <remarks>
		/// AutoInit: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: true in Contact, Morrison.<br/>
		/// </remarks>
		bool AutoInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
