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

/// <summary>UIScoreboardColumnStyle, in Havana, Warsaw.</summary>
public interface IUIScoreboardColumnStyle : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool HasLine { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment TextAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Width { get; set; }
}
