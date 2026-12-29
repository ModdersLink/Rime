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
	/// RemnantInterfacePlayer, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IRemnantInterfacePlayer :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RemnantInterfaceObjectDataList: 'RemnantInterfaceObjectDataBase[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IRemnantInterfaceObjectDataBase?> RemnantInterfaceObjectDataList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorHacked: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0 } in Contact.<br/>
		/// </remarks>
		IVec3 ColorHacked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorNotHacked: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 1.0, y: 0.5, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 ColorNotHacked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorBeingHacked: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Contact.<br/>
		/// </remarks>
		IVec3 ColorBeingHacked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
