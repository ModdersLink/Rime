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

/// <summary>UIHotspotCircle, in Havana.</summary>
public interface IUIHotspotCircle : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float AlphaProgressionOffset { get; set; }
	/// <summary>In Havana.</summary>
	float EndingAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float EndingScale { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LineStyle { get; set; }
	/// <summary>In Havana.</summary>
	float ScaleProgressionOffset { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldSeamlesslyLoop { get; set; }
	/// <summary>In Havana.</summary>
	float StartingAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float StartingScale { get; set; }
}
