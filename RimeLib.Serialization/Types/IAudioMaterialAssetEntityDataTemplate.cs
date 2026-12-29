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
	/// AudioMaterialAssetEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IAudioMaterialAssetEntityDataTemplate :
		IAudioAssetEntityDataTemplate
	{
		/// <remarks>
		/// SecondMaterial: 'MaterialDecl' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Packed: 0 } in Morrison.<br/>
		/// </remarks>
		IMaterialDecl SecondMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstMaterial: 'MaterialDecl' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Packed: 0 } in Morrison.<br/>
		/// </remarks>
		IMaterialDecl FirstMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFirstMaterial: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasFirstMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasSecondMaterial: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasSecondMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
