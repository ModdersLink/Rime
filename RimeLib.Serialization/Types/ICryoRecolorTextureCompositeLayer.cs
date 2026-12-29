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
	/// CryoRecolorTextureCompositeLayer, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICryoRecolorTextureCompositeLayer :
		ICryoTextureCompositeLayer
	{
		/// <remarks>
		/// RecolorMode: 'CryoRecolorMode' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		new CryoRecolorMode RecolorMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputColorSpace: 'CryoRecolorInputColorSpace' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		new CryoRecolorInputColorSpace InputColorSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecolorTertiary: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Madden25.<br/>
		/// </remarks>
		new IVec3 RecolorTertiary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecolorSecondary: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Madden25.<br/>
		/// </remarks>
		new IVec3 RecolorSecondary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecolorPrimary: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Madden25.<br/>
		/// </remarks>
		new IVec3 RecolorPrimary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
