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

/// <summary>PlayAnimationData, in Havana, Warsaw.</summary>
public interface IPlayAnimationData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef Controller { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Looping { get; set; }
}
