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

/// <summary>RichPresenceContext, in Havana, Venice, Warsaw.</summary>
public interface IRichPresenceContext : IDataContainer
{
	CtrRef<IRichPresenceContextValue> DefaultValue { get; set; }
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string StatCode { get; set; }
	RefArray<IRichPresenceContextValue> Values { get; set; }
}
