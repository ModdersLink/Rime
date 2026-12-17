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

/// <summary>SurveyButton, in Havana, Warsaw.</summary>
public interface ISurveyButton : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	UIInputAction Action { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Sid { get; set; }
}
