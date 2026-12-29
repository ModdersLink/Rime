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
	/// CableMeshInput, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface ICableMeshInput
	{
		/// <remarks>
		/// Data: 'CableMeshInputData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { AssetName: "", SandboxFileName: "", LodGroupName: "", CastShadowEnable: 0, Subdivisions: 0, Tension: 0.0, Thickness: 0.0, ConnectionPoints1: null, ConnectionPoints2: null, CrossPlane: false } in Casablanca.<br/>
		/// </remarks>
		ICableMeshInputData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// References: 'CableMeshInputReferences' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Shader: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null }, LodGroup: null, ProceduralAnimation: null } in Casablanca.<br/>
		/// </remarks>
		ICableMeshInputReferences References
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
