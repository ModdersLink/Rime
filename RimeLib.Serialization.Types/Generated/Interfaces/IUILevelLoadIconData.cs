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

/// <summary>UILevelLoadIconData, in Havana, Warsaw.</summary>
public interface IUILevelLoadIconData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string IconName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Label { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 Pos { get; set; }
}
