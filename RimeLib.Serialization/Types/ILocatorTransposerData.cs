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
	/// LocatorTransposerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface ILocatorTransposerData :
		ICinebotTransposerData
	{
		/// <remarks>
		/// CinebotLocatorName: 'CString' in Contact, DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: "" in Contact, DAI, NFS12.<br/>
		/// </remarks>
		string CinebotLocatorName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinebotLocatorIdentifier: 'CinebotLocatorIdentifierAsset' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotLocatorIdentifierAsset? CinebotLocatorIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
