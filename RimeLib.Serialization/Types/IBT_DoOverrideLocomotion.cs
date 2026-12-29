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
	/// BT_DoOverrideLocomotion, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IBT_DoOverrideLocomotion :
		IBTTaskFunc
	{
		/// <remarks>
		/// LocomotionParam: 'ELocomotion' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		ELocomotion LocomotionParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideValue: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float OverrideValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
