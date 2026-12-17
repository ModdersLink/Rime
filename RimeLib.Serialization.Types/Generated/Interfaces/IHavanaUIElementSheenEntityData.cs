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

/// <summary>HavanaUIElementSheenEntityData, in Havana.</summary>
public interface IHavanaUIElementSheenEntityData : IUIElementEntityData
{
	/// <summary>In Havana.</summary>
	List<Vec4> DrawRects { get; set; }
	/// <summary>In Havana.</summary>
	float DurationSec { get; set; }
	/// <summary>In Havana.</summary>
	UIElementBlendType SheenBlendType { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 SheenRectOverride { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
}
