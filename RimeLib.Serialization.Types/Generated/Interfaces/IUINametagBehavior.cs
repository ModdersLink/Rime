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

/// <summary>UINametagBehavior, in Havana, Warsaw.</summary>
public interface IUINametagBehavior : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float CarriableIconFarDistance { get; set; }
	/// <summary>In Havana.</summary>
	float CarriableIconPixelOffsetYClose { get; set; }
	/// <summary>In Havana.</summary>
	float CarriableIconPixelOffsetYFar { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CloseDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagVisibilityConfiguration DistanceVisibility { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagVisibilityConfiguration HealthVisibility { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagVisibilityConfiguration IconVisibility { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MagneticToScreen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagVisibilityConfiguration NameVisibility { get; set; }
}
