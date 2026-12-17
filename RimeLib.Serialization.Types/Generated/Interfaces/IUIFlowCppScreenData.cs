///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>UIFlowCppScreenData, in Havana, Warsaw.</summary>
public interface IUIFlowCppScreenData : IUIViewAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	UIScreenRenderingPass RenderPass { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RenderTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> RootWidget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUICppScreenData> ScreenData { get; set; }
}
