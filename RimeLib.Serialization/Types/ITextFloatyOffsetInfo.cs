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
	/// TextFloatyOffsetInfo, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in DAI.<br/>
	/// </remarks>
	public interface ITextFloatyOffsetInfo
	{
		/// <remarks>
		/// FloatyOffset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 FloatyOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatyType: 'ClientTextFloatyType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		ClientTextFloatyType FloatyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
