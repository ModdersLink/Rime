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

/// <summary>FaceposerComponentData, in Havana, Venice, Warsaw.</summary>
public interface IFaceposerComponentData : IComponentData
{
	List<IAntRef> FacePoseLibrary { get; set; }
	int FacePoseLibraryIndex { get; set; }
	IAntRef FacePoseLibraryReference { get; set; }
	string FacePoserDofSetName { get; set; }
	IAntRef FacePoserEnabled { get; set; }
	float LodDistance { get; set; }
	List<string> ShaderExposedValues { get; set; }
}
