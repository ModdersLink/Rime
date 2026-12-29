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
	/// EnlightenInputInstance, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12, Venice.<br/>
	/// </remarks>
	public interface IEnlightenInputInstance
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12, Venice.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'CString' in NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in NFS12, Venice.<br/>
		/// Default: "" in NFS12, Venice.<br/>
		/// </remarks>
		string Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectVariation: 'CString' in NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in NFS12, Venice.<br/>
		/// Default: "" in NFS12, Venice.<br/>
		/// </remarks>
		string ObjectVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SystemId: 'Int32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		int SystemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
