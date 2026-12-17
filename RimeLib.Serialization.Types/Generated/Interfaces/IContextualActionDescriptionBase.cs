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

/// <summary>ContextualActionDescriptionBase, in Havana.</summary>
public interface IContextualActionDescriptionBase : IDataContainer
{
	/// <summary>In Havana.</summary>
	UICommanderSelectionContext SelectionContext { get; set; }
}
