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
	/// HavanaUIElementSheenEntityData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IHavanaUIElementSheenEntityData :
		IUIElementEntityData
	{
		/// <remarks>
		/// SheenRectOverride: 'Vec4' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec4 SheenRectOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurationSec: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.5 in Havana.<br/>
		/// </remarks>
		float DurationSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "sheen_gradient" in Havana.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawRects: 'Vec4[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IVec4> DrawRects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SheenBlendType: 'UIElementBlendType' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1 in Havana.<br/>
		/// </remarks>
		UIElementBlendType SheenBlendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
