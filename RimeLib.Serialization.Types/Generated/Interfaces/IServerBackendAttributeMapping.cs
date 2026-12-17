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

/// <summary>ServerBackendAttributeMapping, in Venice.</summary>
public interface IServerBackendAttributeMapping : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	ServerBackendAttribute Attribute { get; set; }
	/// <summary>In Venice.</summary>
	string DefaultValue { get; set; }
	/// <summary>In Venice.</summary>
	string Setting { get; set; }
}
