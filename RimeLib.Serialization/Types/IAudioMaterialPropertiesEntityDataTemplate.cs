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
	/// AudioMaterialPropertiesEntityDataTemplate, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAudioMaterialPropertiesEntityDataTemplate :
		ITemplate
	{
		/// <remarks>
		/// Material: 'MaterialDecl' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Packed: 0 } in Morrison.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMaterial: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
