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

/// <summary>EntityTrackData, in Havana, Warsaw.</summary>
public interface IEntityTrackData : IEntityTrackBaseData
{
	/// <summary>In Havana.</summary>
	List<GUID> GuidChain { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IGameObjectData> LinkedEntityData { get; set; }
}
