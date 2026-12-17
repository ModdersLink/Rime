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

/// <summary>UnlockableTextureSliceCollection, in Venice, Warsaw.</summary>
public interface IUnlockableTextureSliceCollection : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	int DefaultValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ITextureSliceUnlockPartData> PossibleValues { get; set; }
}
