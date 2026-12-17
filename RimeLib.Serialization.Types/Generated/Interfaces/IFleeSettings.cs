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

/// <summary>FleeSettings, in Havana, Warsaw.</summary>
public interface IFleeSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> CoverQuery { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverControlSettings> CoverSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMoveSettings> MoveSettings { get; set; }
}
