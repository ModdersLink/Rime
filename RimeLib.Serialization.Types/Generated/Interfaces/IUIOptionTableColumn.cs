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

/// <summary>UIOptionTableColumn, in Havana, Warsaw.</summary>
public interface IUIOptionTableColumn : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	UIElementAlignment TextAlignment { get; set; }
	/// <summary>In Havana.</summary>
	float TextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float expandWeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool rightSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float widthMin { get; set; }
}
