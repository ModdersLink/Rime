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

/// <summary>SoundDataPolicy, in Havana, Warsaw.</summary>
public interface ISoundDataPolicy : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SoundDataReadTarget PrimeTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SoundDataReleaseBehavior ReleaseBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SoundDataRequestBehavior RequestBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SoundDataReadTarget RequestTarget { get; set; }
}
