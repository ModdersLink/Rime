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

/// <summary>TessellationShaderFragmentAsset, in Warsaw.</summary>
public interface ITessellationShaderFragmentAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	string DSFunctionName { get; set; }
	/// <summary>In Warsaw.</summary>
	string DSOutputStructName { get; set; }
	/// <summary>In Warsaw.</summary>
	string HSControlPointFunctionName { get; set; }
	/// <summary>In Warsaw.</summary>
	string HSControlPointOutputStructName { get; set; }
	/// <summary>In Warsaw.</summary>
	string HSPatchConstantFunctionName { get; set; }
	/// <summary>In Warsaw.</summary>
	string HSPatchConstantOutputStructName { get; set; }
	/// <summary>In Warsaw.</summary>
	string SourceFile { get; set; }
	/// <summary>In Warsaw.</summary>
	string VSOutputStructName { get; set; }
}
