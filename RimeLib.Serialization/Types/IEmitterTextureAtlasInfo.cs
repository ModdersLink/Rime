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
	/// EmitterTextureAtlasInfo, declared in Jupiter, MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Jupiter, MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IEmitterTextureAtlasInfo
	{
		/// <remarks>
		/// TextureName: 'CString' in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Default: "" in Jupiter, MOHW, NFS12, Venice.<br/>
		/// </remarks>
		string TextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinUv: 'Vec2' in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Jupiter, NFS12, Venice.<br/>
		/// </remarks>
		IVec2 MinUv
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxUv: 'Vec2' in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Jupiter, NFS12, Venice.<br/>
		/// </remarks>
		IVec2 MaxUv
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
