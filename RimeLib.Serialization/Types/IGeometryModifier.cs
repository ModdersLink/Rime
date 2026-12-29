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
	/// GeometryModifier, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IGeometryModifier :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// FacePoserLibrary: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAntRef FacePoserLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonesPerSubset: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> BonesPerSubset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonesPerVertex: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> BonesPerVertex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceSpaceResource: 'ResourceRef' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// </remarks>
		ResourceRef SourceSpaceResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubsetCounts: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> SubsetCounts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceSpaceEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		bool SourceSpaceEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceSpaceNormalsEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		bool SourceSpaceNormalsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
