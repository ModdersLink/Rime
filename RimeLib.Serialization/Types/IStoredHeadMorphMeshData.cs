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
	/// StoredHeadMorphMeshData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStoredHeadMorphMeshData :
		IHeadMeshData
	{
		/// <remarks>
		/// TargetsId: 'Guid' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Contact.<br/>
		/// </remarks>
		Guid TargetsId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneHandles: 'UInt32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<uint> BoneHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Presets: 'StoredHeadMorphPreset[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStoredHeadMorphPreset> Presets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadTextures: 'StoredHeadTexture[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStoredHeadTexture> HeadTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
