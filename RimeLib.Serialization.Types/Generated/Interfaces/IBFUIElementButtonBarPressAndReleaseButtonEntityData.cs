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

/// <summary>BFUIElementButtonBarPressAndReleaseButtonEntityData, in Havana, Warsaw.</summary>
public interface IBFUIElementButtonBarPressAndReleaseButtonEntityData : IBFUIElementButtonBarButtonEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTrigger> ActionRelease { get; set; }
}
