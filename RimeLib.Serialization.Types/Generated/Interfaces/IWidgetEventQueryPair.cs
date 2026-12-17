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

/// <summary>WidgetEventQueryPair, in Havana, Venice, Warsaw.</summary>
public interface IWidgetEventQueryPair : IEbxSerializable
{
	string InstanceName { get; set; }
	bool IsOutput { get; set; }
	string Name { get; set; }
	UIWidgetEventID Query { get; set; }
}
