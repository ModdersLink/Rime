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

/// <summary>UIElementSlice9FillData, in Havana, Warsaw.</summary>
public interface IUIElementSlice9FillData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	int ExpandBottom { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ExpandLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ExpandRight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ExpandTop { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FillCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MarginBottom { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MarginLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MarginRight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MarginTop { get; set; }
	/// <summary>In Havana.</summary>
	int OriginalTextureSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Scale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TiledFill { get; set; }
}
