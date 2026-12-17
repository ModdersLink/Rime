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

/// <summary>UIOptionsScreenAdjustScreenData, in Havana, Warsaw.</summary>
public interface IUIOptionsScreenAdjustScreenData : IBFUICppScreenData
{
	/// <summary>In Havana, Warsaw.</summary>
	string ArrowTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DownArrowOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LeftArrowOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ResetDefaultTitle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RightArrowOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SafeAreaStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int UpArrowOffset { get; set; }
}
