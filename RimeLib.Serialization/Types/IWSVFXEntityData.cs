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
	/// WSVFXEntityData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IWSVFXEntityData :
		IDicePlayVFXEntityData,
		IWSVFXEntityBaseData
	{
		/// <remarks>
		/// Effect: 'EffectBlueprint' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		new IEffectBlueprint? Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFullScreen: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		new bool IsFullScreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
