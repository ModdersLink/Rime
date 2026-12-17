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

/// <summary>UnlockableColorCollection, in Venice, Warsaw.</summary>
public interface IUnlockableColorCollection : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IColorReference> DefaultValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IColorUnlockPartData> PossibleValues { get; set; }
}
