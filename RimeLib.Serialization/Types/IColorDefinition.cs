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
	/// ColorDefinition, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IColorDefinition
	{
		/// <remarks>
		/// SelectedColor: 'PlayArtColor' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		PlayArtColor SelectedColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Color32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { red: 255, green: 255, blue: 255, alpha: 255 } in Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
