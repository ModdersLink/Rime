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

/// <summary>AuthoredContextualActionDescription, in Havana.</summary>
public interface IAuthoredContextualActionDescription : IContextualActionDescriptionBase
{
	/// <summary>In Havana.</summary>
	IUIElementText OverrideText { get; set; }
}
