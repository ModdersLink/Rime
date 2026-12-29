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
	/// LocatorTransposerEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface ILocatorTransposerEntityData :
		ICinebotTransposerEntityData
	{
		/// <remarks>
		/// CinebotLocatorName: 'CString' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string CinebotLocatorName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
