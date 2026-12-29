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
	/// WSUIElementBitmapEntityData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IWSUIElementBitmapEntityData :
		IWSUIBatchableElementData
	{
		/// <remarks>
		/// UVRect: 'Vec4' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Whiteshark.<br/>
		/// </remarks>
		IVec4 UVRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesaturateAmount: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float DesaturateAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMode: 'UIBlendMode' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1 in Whiteshark.<br/>
		/// </remarks>
		new UIBlendMode BlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
