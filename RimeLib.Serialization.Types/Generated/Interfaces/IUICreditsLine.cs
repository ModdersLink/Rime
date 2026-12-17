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

/// <summary>UICreditsLine, in Venice.</summary>
public interface IUICreditsLine : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	string Text { get; set; }
	/// <summary>In Venice.</summary>
	UICreditsTextType TextType { get; set; }
}
