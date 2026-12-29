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
	/// LightmapGenLightPrepassComponentData, declared in FC25, FC26, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25.<br/>
	/// </remarks>
	public interface ILightmapGenLightPrepassComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// PassType: 'LightPrepassType' in FC25, FC26, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		LightPrepassType PassType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
