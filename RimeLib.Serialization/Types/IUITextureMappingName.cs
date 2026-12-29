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
	/// UITextureMappingName, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IUITextureMappingName
	{
		/// <remarks>
		/// TextureRef: 'UITextureMappingIdReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TextureId: "" } in Morrison.<br/>
		/// </remarks>
		IUITextureMappingIdReference TextureRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference TextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
