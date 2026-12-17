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

/// <summary>OrderReadiness, in Venice.</summary>
public interface IOrderReadiness : IUrgencyUserData
{
	/// <summary>In Venice.</summary>
	ReadinessState MinimumReadiness { get; set; }
	/// <summary>In Venice.</summary>
	string OrderType { get; set; }
}
