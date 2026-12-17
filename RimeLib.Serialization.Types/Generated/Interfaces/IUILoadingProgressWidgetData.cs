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

/// <summary>UILoadingProgressWidgetData, in Havana, Warsaw.</summary>
public interface IUILoadingProgressWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BlinkRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BlinkTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DeleteTextTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PostBlinkTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PreBlinkTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TypingTime { get; set; }
}
