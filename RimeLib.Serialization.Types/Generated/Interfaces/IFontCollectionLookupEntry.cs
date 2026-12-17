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

/// <summary>FontCollectionLookupEntry, in Havana, Warsaw.</summary>
public interface IFontCollectionLookupEntry : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string CollectionBasePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LanguageFormat Language { get; set; }
}
