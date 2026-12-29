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
	/// CarLiveryDecal, declared in Excalibur, Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ICarLiveryDecal :
		IBlueprint
	{
		/// <remarks>
		/// Diffuse: 'TextureAsset' in Excalibur, Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter.<br/>
		/// </remarks>
		ITextureAsset? Diffuse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Highlight: 'TextureAsset' in Excalibur, Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter.<br/>
		/// </remarks>
		ITextureAsset? Highlight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedAreas: 'Vec4[]' in Excalibur, Genesis.<br/>
		/// Flags: none in Excalibur, Genesis.<br/>
		/// </remarks>
		IList<IVec4> AllowedAreas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalType: 'LiveryDecalType' in Excalibur, Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis.<br/>
		/// Default: 0 in Excalibur, Genesis.<br/>
		/// </remarks>
		LiveryDecalType DecalType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
