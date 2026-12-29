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
	/// UIColorPickerBinding, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIColorPickerBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// ColorData: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo ColorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultColor: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in DAI.<br/>
		/// </remarks>
		IVec3 DefaultColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
