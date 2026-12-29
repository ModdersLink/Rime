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
	/// BT_DoMoveStyle, declared in NFS12, PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, PVZGW1.<br/>
	/// </remarks>
	public interface IBT_DoMoveStyle :
		IBTTaskFunc
	{
		/// <remarks>
		/// MoveStyle: 'EMove' in NFS12, PVZGW1.<br/>
		/// Flags: none in NFS12, Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 1 in NFS12, PVZGW1.<br/>
		/// </remarks>
		EMove MoveStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orientation: 'OrientMode' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: -1 in PVZGW1.<br/>
		/// </remarks>
		OrientMode Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interest: 'PointOfInterestType' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: -1 in PVZGW1.<br/>
		/// </remarks>
		PointOfInterestType Interest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalRadius: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.0 in PVZGW1.<br/>
		/// </remarks>
		float AdditionalRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
