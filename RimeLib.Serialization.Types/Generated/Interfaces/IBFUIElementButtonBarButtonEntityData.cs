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

/// <summary>BFUIElementButtonBarButtonEntityData, in Havana, Warsaw.</summary>
public interface IBFUIElementButtonBarButtonEntityData : IUIElementEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTrigger> Action { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIButtonBarData> Data { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawInPlace { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowWhenDisabled { get; set; }
}
