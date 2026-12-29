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
	/// MeshRootEmitterNode, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IMeshRootEmitterNode :
		IVisibleRootEmitterNode
	{
		/// <remarks>
		/// AnimationParameters: 'Vec4' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Roboto.<br/>
		/// </remarks>
		IVec4 AnimationParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderFragment: 'VertexShaderFragmentAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IVertexShaderFragmentAsset? ShaderFragment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'MeshAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IMeshAsset? Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
