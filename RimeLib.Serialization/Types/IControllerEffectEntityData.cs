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
	/// ControllerEffectEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IControllerEffectEntityData :
		IEffectEntityData
	{
		/// <remarks>
		/// Asset: 'ControllerEffectAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IControllerEffectAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGlobalEffect: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool IsGlobalEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
