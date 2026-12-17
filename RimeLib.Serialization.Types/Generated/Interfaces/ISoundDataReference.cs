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

/// <summary>SoundDataReference, in Havana, Warsaw.</summary>
public interface ISoundDataReference : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IDataContainer> DataOwner { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoundDataAsset> SoundData { get; set; }
}
