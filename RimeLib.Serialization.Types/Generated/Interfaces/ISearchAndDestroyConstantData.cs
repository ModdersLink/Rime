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

/// <summary>SearchAndDestroyConstantData, in Venice.</summary>
public interface ISearchAndDestroyConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float DefaultSearchAndDestroyRadius { get; set; }
	/// <summary>In Venice.</summary>
	float TimeToWaitMax { get; set; }
	/// <summary>In Venice.</summary>
	float TimeToWaitMin { get; set; }
}
