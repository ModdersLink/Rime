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

/// <summary>UIHavanaElementSensingIndicatorEntityData, in Havana.</summary>
public interface IUIHavanaElementSensingIndicatorEntityData : IUIElementBitmapEntityData
{
	/// <summary>In Havana.</summary>
	float AlphaThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float BumpDuration { get; set; }
	/// <summary>In Havana.</summary>
	float BumpExponent { get; set; }
	/// <summary>In Havana.</summary>
	float BumpMaxScale { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor Color0 { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor Color1 { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor Color2 { get; set; }
	/// <summary>In Havana.</summary>
	float MinTimeToFill { get; set; }
	/// <summary>In Havana.</summary>
	float OffsetMax { get; set; }
	/// <summary>In Havana.</summary>
	float OffsetMin { get; set; }
	/// <summary>In Havana.</summary>
	float PipBumpDuration { get; set; }
	/// <summary>In Havana.</summary>
	float PipBumpExponent { get; set; }
	/// <summary>In Havana.</summary>
	float PipBumpMaxScale { get; set; }
	/// <summary>In Havana.</summary>
	float PipHeight { get; set; }
	/// <summary>In Havana.</summary>
	bool PipIsEnabled { get; set; }
	/// <summary>In Havana.</summary>
	float PipOffset { get; set; }
	/// <summary>In Havana.</summary>
	string PipTextureId { get; set; }
	/// <summary>In Havana.</summary>
	float PipWidth { get; set; }
}
