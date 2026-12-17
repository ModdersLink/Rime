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

/// <summary>LinkConnection, in Havana, Venice, Warsaw.</summary>
public interface ILinkConnection : IEbxSerializable
{
	CtrRef<IDataContainer> Source { get; set; }
	int SourceFieldId { get; set; }
	CtrRef<IDataContainer> Target { get; set; }
	int TargetFieldId { get; set; }
}
