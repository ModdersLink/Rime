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

/// <summary>UIElementStatbarStyle, in Havana, Warsaw.</summary>
public interface IUIElementStatbarStyle : IUIElementStyle
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> BarFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment HorizontalAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> RectFill { get; set; }
}
