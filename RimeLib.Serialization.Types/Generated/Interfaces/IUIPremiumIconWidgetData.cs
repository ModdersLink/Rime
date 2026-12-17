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

/// <summary>UIPremiumIconWidgetData, in Warsaw.</summary>
public interface IUIPremiumIconWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIAnimatedTextureAsset> EnteringAnimation { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIAnimatedTextureAsset> LoopingActiveAnimation { get; set; }
}
