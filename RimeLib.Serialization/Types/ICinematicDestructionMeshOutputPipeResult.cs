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
	/// CinematicDestructionMeshOutputPipeResult, declared in Contact, Incom, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ICinematicDestructionMeshOutputPipeResult :
		ICinematicDestructionOutputPipeResult
	{
		/// <remarks>
		/// IndexBuffer: 'CinematicDestructionAutoMeshGeneratedIndexBuffer' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Contact, Pamplona, Tunguska, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { AttributeCode: 0 } in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		ICinematicDestructionAutoMeshGeneratedIndexBuffer IndexBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VertexAttributes: 'CinematicDestructionAutoMeshGeneratedVertexAttribute[]' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ICinematicDestructionAutoMeshGeneratedVertexAttribute> VertexAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureAttributes: 'CinematicDestructionAutoMeshGeneratedTextureAttribute[]' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ICinematicDestructionAutoMeshGeneratedTextureAttribute> TextureAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplaceIndexBuffer: 'Boolean' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: false in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool ReplaceIndexBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialAttributes: 'CinematicDestructionAutoMeshGeneratedVertexAttribute[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<ICinematicDestructionAutoMeshGeneratedVertexAttribute> MaterialAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
