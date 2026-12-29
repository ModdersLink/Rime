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
	/// CameraStateEffectAsset, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ICameraStateEffectAsset :
		ICameraEffectAsset
	{
		/// <remarks>
		/// Modes: 'CameraStateEffectNode[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<ICameraStateEffectNode?> Modes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
