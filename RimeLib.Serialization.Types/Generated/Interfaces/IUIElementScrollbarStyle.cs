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

/// <summary>UIElementScrollbarStyle, in Havana, Warsaw.</summary>
public interface IUIElementScrollbarStyle : IUIElementStyle
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillBehindHandle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> StyleDown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> StyleHandle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> StyleUp { get; set; }
}
