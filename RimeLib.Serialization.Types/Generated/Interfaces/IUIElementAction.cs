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

/// <summary>UIElementAction, in Havana, Warsaw.</summary>
public interface IUIElementAction : IUIElementTrigger
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAsset> ActionAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Key { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> Params { get; set; }
}
