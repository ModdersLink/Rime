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
	/// CarSwatch, declared in Excalibur, Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ICarSwatch :
		IAsset
	{
		/// <remarks>
		/// Options: 'CarCustomizationProperties[]' in Excalibur, Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter.<br/>
		/// </remarks>
		IList<ICarCustomizationProperties?> Options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Paints: 'CarPaint[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<ICarPaint?> Paints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
