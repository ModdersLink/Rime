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

/// <summary>BFUIElement3SliceStatbarEntityData, in Havana, Warsaw.</summary>
public interface IBFUIElement3SliceStatbarEntityData : IUIElementStatbarBaseEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IBFUIColorizationData ColorizationData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RightAligned { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarStyle> Style { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseColorization { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Vertical { get; set; }
}
