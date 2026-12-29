///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// CableMeshInputReferences, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface ICableMeshInputReferences
	{
		/// <remarks>
		/// Shader: 'SurfaceShaderInstanceDataStruct' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Casablanca.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodGroup: 'MeshLodGroup' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IMeshLodGroup? LodGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralAnimation: 'ProceduralAnimationTypeSimple' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IProceduralAnimationTypeSimple? ProceduralAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
