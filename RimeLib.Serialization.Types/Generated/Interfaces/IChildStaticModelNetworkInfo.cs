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

/// <summary>ChildStaticModelNetworkInfo, in Havana, Venice, Warsaw.</summary>
public interface IChildStaticModelNetworkInfo : IEbxSerializable
{
	uint InstanceIndex { get; set; }
	IndexRange NetworkRange { get; set; }
	uint ParentHealthStateIndex { get; set; }
	uint ParentPartComponentIndex { get; set; }
}
