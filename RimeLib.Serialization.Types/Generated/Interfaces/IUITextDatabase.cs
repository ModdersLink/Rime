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

/// <summary>UITextDatabase, in Havana, Venice, Warsaw.</summary>
public interface IUITextDatabase : IAsset
{
	GUID BinaryChunk { get; set; }
	uint BinaryChunkSize { get; set; }
	GUID HistogramChunk { get; set; }
	uint HistogramChunkSize { get; set; }
	LanguageFormat Language { get; set; }
}
