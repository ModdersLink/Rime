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

/// <summary>UIHavanaGCBCTutorialSlide, in Havana.</summary>
public interface IUIHavanaGCBCTutorialSlide : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	List<string> TutorialText { get; set; }
}
