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
	/// OpticksBorderTextureRatio, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IOpticksBorderTextureRatio
	{
		/// <remarks>
		/// Texture: 'TextureAsset' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		ITextureAsset? Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AspectRatio: 'OpticksAspectRatio' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		OpticksAspectRatio AspectRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
