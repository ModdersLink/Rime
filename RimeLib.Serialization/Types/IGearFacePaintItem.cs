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
	/// GearFacePaintItem, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IGearFacePaintItem :
		IFootballCharacterItemBase
	{
		/// <remarks>
		/// FacePaintChannels: 'Vec4' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		IVec4 FacePaintChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
