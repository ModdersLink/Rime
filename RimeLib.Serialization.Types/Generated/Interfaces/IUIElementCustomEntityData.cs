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

/// <summary>UIElementCustomEntityData, in Havana, Warsaw.</summary>
public interface IUIElementCustomEntityData : IUIElementEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementGenericStyle> Style { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementText Text { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TextureId { get; set; }
}
