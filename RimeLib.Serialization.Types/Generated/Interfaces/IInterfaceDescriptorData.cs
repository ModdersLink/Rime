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

/// <summary>InterfaceDescriptorData, in Havana, Venice, Warsaw.</summary>
public interface IInterfaceDescriptorData : IDynamicDataContainer
{
	List<IDynamicEvent> InputEvents { get; set; }
	List<IDynamicLink> InputLinks { get; set; }
	List<IDynamicEvent> OutputEvents { get; set; }
	List<IDynamicLink> OutputLinks { get; set; }
}
