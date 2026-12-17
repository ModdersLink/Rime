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

/// <summary>UIShieldIconConfiguration, in Havana, Warsaw.</summary>
public interface IUIShieldIconConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float BlinkRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PortableGadgetIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PortableShieldIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string VehicleShieldIcon { get; set; }
}
