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

/// <summary>ExplosionPackTripwireTrigger, in Warsaw.</summary>
public interface IExplosionPackTripwireTrigger : IExplosionPackTrigger
{
	/// <summary>In Warsaw.</summary>
	CtrRef<ITripwireEntityData> Tripwire { get; set; }
}
