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

/// <summary>CoverEntityData, in Venice.</summary>
public interface ICoverEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	CoverType CoverType { get; set; }
	/// <summary>In Venice.</summary>
	bool LeftEdgeBlocked { get; set; }
	/// <summary>In Venice.</summary>
	bool RightEdgeBlocked { get; set; }
	/// <summary>In Venice.</summary>
	List<ICoverSlot> Slots { get; set; }
	/// <summary>In Venice.</summary>
	bool TopBlocked { get; set; }
	/// <summary>In Venice.</summary>
	float Width { get; set; }
}
