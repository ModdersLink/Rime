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
	/// SkinnedSocketObjectData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ISkinnedSocketObjectData :
		ISocketObjectData
	{
		/// <remarks>
		/// FaceposerLibraryIndex: 'Int32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: -1 in NFS12, Venice.<br/>
		/// </remarks>
		int FaceposerLibraryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
