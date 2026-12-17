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

/// <summary>SpartaTextElementEntityData, in Warsaw.</summary>
public interface ISpartaTextElementEntityData : IUIElementEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFontEffect> Effect { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFontStyle> Style { get; set; }
	/// <summary>In Warsaw.</summary>
	string Text { get; set; }
}
