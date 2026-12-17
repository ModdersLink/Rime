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

/// <summary>SchematicChannelAsset, in Havana, Warsaw.</summary>
public interface ISchematicChannelAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IEventChannel> Events { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ILinkChannel> Links { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IPropertyChannel> Properties { get; set; }
}
