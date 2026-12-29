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
	/// NfsFontToGlyphCacheMapping, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INfsFontToGlyphCacheMapping :
		IDataContainer
	{
		/// <remarks>
		/// FontStylesWithEffectsInCache: 'FontStyleWithEffects[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IFontStyleWithEffects> FontStylesWithEffectsInCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetCacheType: 'NfsGlyphCacheType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		NfsGlyphCacheType TargetCacheType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
