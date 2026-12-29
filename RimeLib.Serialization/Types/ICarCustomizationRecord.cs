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
	/// CarCustomizationRecord, declared in Excalibur, Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ICarCustomizationRecord
	{
		/// <remarks>
		/// Customization: 'CarCustomization' in Excalibur, Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter.<br/>
		/// </remarks>
		ICarCustomization? Customization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layers: 'CarCustomizationLayerRecord[]' in Excalibur, Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter.<br/>
		/// </remarks>
		IList<ICarCustomizationLayerRecord> Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
